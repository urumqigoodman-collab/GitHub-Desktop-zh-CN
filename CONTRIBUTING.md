# 🤝 帮忙改进译文

可以直接[反馈漏译或错译](https://github.com/urumqigoodman-collab/GitHub-Desktop-zh-CN/issues/new/choose)。请写明在哪个菜单或窗口看到了什么，推荐怎么翻译。请勿上传私人仓库、登录信息、原版脚本或本地备份。

## ✏️ 修改词表

在 [translations](translations) 里搜索英文或现有中文。每行的五项依次是 UTF-8 字节偏移、原字节数、文本类型、英文原文和中文译文。

```json
[204171,13,"string","&Options…","设置(&O)…"]
```

只修改最后一项。保留菜单访问键（如 `&O`）、模板片段两端有意义的空格、标点及动态值位置。同一句英文在不同位置可能有不同含义。不要把 Git 命令、分支名或程序内部标识当成界面文案。

## 🛠️ 从源码构建

请使用 Windows x64、.NET Framework 4.x 的 64 位 C# 编译器和 Windows PowerShell 5.1。以下命令均在项目根目录运行。

**直接编译已有补丁**　仓库已带有 `patch.json`，无需安装 Node.js。

```powershell
.\build.cmd
```

**重新生成补丁**　编辑词表后需要 Node.js 22 或更高版本，无需安装 npm 依赖。脚本优先读取本机 4.0.1 的原件备份，其次读取默认安装目录。也可以在命令末尾指定包含三个原版 JS 文件的目录。

```powershell
node scripts/build-patch.cjs
node scripts/build-patch.cjs --check
.\build.cmd
```

`--check` 只做比较，不写入文件。脚本核对原件和词表结构、检查菜单访问键，并在内存中解析替换后的 JavaScript。它不会执行 GitHub Desktop 的脚本。首发版 `patch.json` 的 SHA-256 为 `5FB03FFEA8F14CAAEC5B3648378C4A8F1BD2B04616FCE71907A127922414BC58`。

构建结果在 `dist` 下。每次修改数据后都要重新编译，因为启动器内嵌了对应补丁的校验值。只读检查可用以下命令。

```powershell
.\dist\DesktopZh.exe Check
```

如果已经安装了其他修订版，请先用对应旧包的一键还原，再验证新包。版本或哈希不匹配时请停下核对，不要修改检测条件。

## 🧪 提交前检查

- 检查 `git diff`，确认只有预期的词表与生成的 `patch.json` 发生变化。
- 用测试仓库确认涉及的界面显示、按钮、快捷键和一键还原。请说明实际测试过的操作。
- 提交 Pull Request 时附上原文、推荐译法和使用场景。不要提交 `dist`、原版程序、缓存或日志。
