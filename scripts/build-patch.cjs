'use strict'

// Node.js 22+。只读原件，在内存中生成结果并做语法检查。
const fs = require('node:fs')
const path = require('node:path')
const { createHash } = require('node:crypto')
const { Script } = require('node:vm')
const assert = require('node:assert/strict')

const root = path.resolve(__dirname, '..')
const hash = data => createHash('sha256').update(data).digest('hex').toUpperCase()
const version = '4.0.1'
// 每项依次是原文件 SHA-256 和词表前四列的 SHA-256，编辑译文时无需修改。
const specs = {
  'main.js': [
    'ED7B5643A4C802C666E4CADBED4751EF7D57B846B6DA2DF70D35CBD52C4AA15D',
    '1F62AB3D493C0AF8F90A52FE11B5986734CB862B62DBA5998A78F126BA4509BC'
  ],
  'renderer.js': [
    'DF3EB963FD15715825A73F28309F16F559885DBA9C1400C80B7BAFFAA4884BFF',
    '64096900A36F99EA2DB99033570AD243431E179B259C160019D12572EABEAB9A'
  ],
  'crash.js': [
    'CE6B4B3B26DCD6D77EE2D0695E4900778A61DFDD9A27D0F041EC5D706E85B09F',
    '97999D463963DF48799B4B2BD800221592BB67813A6E45AEED55D16FC4435837'
  ]
}

function encode(kind, text) {
  assert(typeof text === 'string' && !/[\u0000\u2028-\u202e\u2066-\u2069\ufffd]|\$\{/.test(text),
    '译文含有不支持的字符或模板表达式')
  // JSON 形式的字符串字面量会转义引号和反斜杠。模板片段不包含变量表达式。
  const quoted = JSON.stringify(text)
  if (kind === 'string') return quoted
  const body = quoted.slice(1, -1).replaceAll('\x60', '\\\x60')
  if (kind === 'head') return '`' + body
  if (kind === 'tail') return body + '`'
  assert.equal(kind, 'template')
  return body
}

function build(dir, name) {
  const [before, layout] = specs[name]
  const source = fs.readFileSync(path.join(dir, name))
  assert(hash(source) === before, name + ' 不是受支持的 4.0.1 x64 原件')
  const table = path.join(root, 'translations', name.replace('.js', '.json'))
  const rows = JSON.parse(fs.readFileSync(table, 'utf8'))
  assert(hash(JSON.stringify(rows.map(row => row.slice(0, 4)))) === layout,
    name + ' 词表结构或原文已改变，请只修改每行最后的中文译文')
  const keys = text => text.toUpperCase().match(/&[A-Z]/g)

  let cursor = 0
  const parts = []
  const edits = rows.map(([offset, length, kind, en, zh], index) => {
    const text = encode(kind, zh)
    // 动态菜单的访问键可能从变量前移到变量后，合并两段检查。
    if (kind !== 'tail') {
      const next = kind === 'head' && rows.slice(index + 1).find(row => row[2] !== 'string')
      const tail = next?.[2] === 'tail' ? next : null
      assert.deepEqual(keys(zh + (tail?.[4] ?? '')), keys(en + (tail?.[3] ?? '')),
        name + ' @' + offset + ' 菜单访问键发生变化')
    }
    parts.push(source.subarray(cursor, offset), Buffer.from(text))
    cursor = offset + length
    return [offset, length, text]
  })
  parts.push(source.subarray(cursor))
  const result = Buffer.concat(parts)
  try {
    new Script(result.toString('utf8'), { filename: name })
  } catch (error) {
    throw new Error(name + ' 语法检查失败：' + error.message)
  }
  console.log(name, edits.length, '处')
  return { name, before, after: hash(result), edits }
}

const args = process.argv.slice(2)
const check = args.includes('--check')
const dirs = args.filter(arg => arg !== '--check')
assert(dirs.length <= 1, '用法：node scripts/build-patch.cjs [原件目录] [--check]')
const local = process.env.LOCALAPPDATA
if (!dirs.length && local) {
  dirs.push(path.join(local, 'GitHubDesktop-ZhCN', version + '-x64'))
  dirs.push(path.join(local, 'GitHubDesktop', 'app-' + version, 'resources', 'app'))
}
const names = Object.keys(specs)
const dir = dirs.find(d => names.every(name => fs.existsSync(path.join(d, name))))
assert(dir, '请指定含有 main.js、renderer.js 和 crash.js 的原版目录')
const patch = JSON.stringify({ version, files: names.map(name => build(dir, name)) })
const output = path.join(root, 'patch.json')
if (check) {
  assert(hash(fs.readFileSync(output)) === hash(patch), '构建结果与仓库中的 patch.json 不一致')
  console.log('patch.json 字节一致')
} else {
  fs.writeFileSync(output, patch)
}
console.log('SHA-256', hash(patch))
