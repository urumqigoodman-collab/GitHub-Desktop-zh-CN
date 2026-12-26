<h1 align="center">🌏 GitHub Desktop 简体中文补丁</h1>

<p align="center">
  <kbd>🖥️ Windows x64</kbd>　<kbd>📌 4.0.1</kbd>　<kbd>🛡️ 离线安装</kbd>　<kbd>📜 MIT</kbd>
</p>

<p align="center">
  <strong>3,203 处中文界面文本，保留原有快捷键。</strong><br>
  双击汉化　·　自动备份　·　一键还原
</p>

<h3 align="center">📥 <a href="https://github.com/urumqigoodman-collab/GitHub-Desktop-zh-CN/releases/download/v4.0.1-zh.1/GitHubDesktop-4.0.1-zh-CN.zip">下载简体中文补丁 ZIP</a>　<code>61.9 KB</code></h3>

<p align="center">
  <a href="https://github.com/urumqigoodman-collab/GitHub-Desktop-zh-CN/releases/tag/v4.0.1-zh.1">📦 版本详情</a>　·　
  <a href="#install">🚀 安装与还原</a>　·　
  <a href="#faq">💬 常见问题</a>　·　
  <a href="https://github.com/urumqigoodman-collab/GitHub-Desktop-zh-CN/issues/new/choose">🐛 反馈问题</a>
</p>

> [!IMPORTANT]
> 这是社区维护的非官方补丁，**仅支持 Windows x64 上的 GitHub Desktop 4.0.1**，需安装在当前用户的默认目录。先在 `Help → About GitHub Desktop` 查看版本。已更新到其他版本的用户请保留当前版本，等待对应补丁。

<a id="install"></a>
## 🚀 安装与还原

1. **下载** [GitHubDesktop-4.0.1-zh-CN.zip](https://github.com/urumqigoodman-collab/GitHub-Desktop-zh-CN/releases/download/v4.0.1-zh.1/GitHubDesktop-4.0.1-zh-CN.zip)，右键选择「全部解压」。发布页上的 `Source code` 是给开发者的源码包。
2. **汉化**　等提交、推送或合并结束，双击解压目录里的 **`一键汉化.cmd`**。工具会核对版本、备份原件并重启应用。
3. **检查**　看左上角是否出现「文件」「编辑」「视图」。以后照常打开 GitHub Desktop 即可。

想换回英文？在相同版本上双击 **`一键还原.cmd`**。还原依赖这台电脑上的原始备份，请保留它。

<details>
<summary>🔎 如何核对下载文件？</summary>

在 ZIP 所在目录打开 PowerShell，运行以下命令。

```powershell
Get-FileHash .\GitHubDesktop-4.0.1-zh-CN.zip -Algorithm SHA256
```

首发包的 SHA-256 应为

```text
3A09BFBED00A84FCBBE592DF7AC57047399769119B2DF09A54A30B921FAD0BD3
```

校验值不一致时请停止运行。从源码自行编译时，编译时间和压缩包时间戳会有所不同，可以单独[验证补丁数据](CONTRIBUTING.md)。

</details>

## 🧭 常用按钮对照

| 英文界面 | 汉化后 | 什么时候用 |
| --- | --- | --- |
| Clone repository… | 克隆仓库… | 把已有的项目下载到电脑 |
| Changes / History | 更改 / 历史记录 | 查看待提交的文件或过去的提交 |
| Fetch origin | 获取 origin | 看远程有没有更新，先不合并 |
| Pull origin | 拉取 origin | 把远程更新合入当前分支 |
| Push origin | 推送 origin | 把本地提交上传到远程 |
| New branch… | 新建分支… | 单独尝试新改动 |
| Merge into current branch… | 合并到当前分支… | 把另一条分支的改动合进来 |

`origin` 是远程仓库的常用名称，`main` 是常见的分支名。它们会按你的项目原样显示。

## 🧩 汉化范围

共修改 **3,203 处界面文本**，按原文件中的位置计数，包含重复出现的文字。

| 模块 | 覆盖内容 | 文本位置 |
| --- | --- | ---: |
| [主界面](translations/renderer.json) | 首页、创建与克隆、提交、同步、分支、冲突处理、设置、登录和操作提示 | 3,058 |
| [菜单与弹窗](translations/main.json) | 顶部菜单、部分右键操作、确认框和错误提示 | 135 |
| [崩溃提示](translations/crash.json) | 应用异常时的提示和操作按钮 | 10 |

**仍可能看到英文**　部分系统菜单、动态操作名、文件状态、默认提交摘要、法律条款和 Git 或服务器返回的原始错误。保留原始错误便于检索，保留默认摘要可避免改变实际提交内容。

已在 Windows x64 上实测启动、安装、还原、创建与克隆仓库、提交、推送与拉取、切换分支、合并和冲突处理。同步与冲突测试使用本地测试仓库。未逐一验证第三方登录和所有异常场景。

<a id="faq"></a>
## 💬 常见问题

<details>
<summary>需要管理员权限、Node.js 或重新登录吗？</summary>

使用发布包无需管理员权限或额外开发环境。补丁工具离线工作，不读取账号、凭据、仓库或 Git 配置。GitHub Desktop 自身仍会正常联网。

</details>

<details>
<summary>它改了哪些文件？备份放在哪里？</summary>

工具先校验程序版本、架构和脚本的 SHA-256，只改 `resources\app` 下 `main.js`、`renderer.js`、`crash.js` 的指定界面文字。原件完整备份在以下目录，可把路径粘贴到资源管理器的地址栏。

```text
%LOCALAPPDATA%\GitHubDesktop-ZhCN\4.0.1-x64
```

分享给朋友只需发送发布页链接。每台电脑都会单独备份。

</details>

<details>
<summary>提示版本不匹配、文件被修改或备份异常怎么办？</summary>

工具遇到版本、原件或备份校验不符会停止。如果装过其他汉化包，请先用原工具还原。如果应用已更新，旧补丁不再适用。请保留备份和报错内容，不要强行覆盖文件。

</details>

<details>
<summary>系统拦截了补丁怎么办？</summary>

发布包中的程序未做代码签名。请保持系统防护开启，先检查下载来源和校验值。有疑虑时可审阅 [C# 源码](DesktopZh.cs) 并[自行构建](CONTRIBUTING.md)。

</details>

## 🤝 参与翻译

发现漏译、错译或文字显示不全？可以[反馈问题](https://github.com/urumqigoodman-collab/GitHub-Desktop-zh-CN/issues/new/choose)，也可以按[贡献指南](CONTRIBUTING.md)修改译文并提交 Pull Request。公开截图前请遮住邮箱、仓库名、文件路径和令牌。

## 📜 开源许可与致谢

本项目采用 [MIT 许可](LICENSE)。GitHub Desktop 由 [desktop/desktop](https://github.com/desktop/desktop) 开发，界面原文沿用[上游许可](docs/LICENSE-desktop.txt)。

感谢 [Johnserf-Seed 的简体中文语言包](https://github.com/Johnserf-Seed/GitHub-Desktop-Chinese-Language-Pack) 提供翻译词典基础（[词典许可](package/LICENSE-dictionary.txt)），以及 [zetaloop/desktop](https://github.com/zetaloop/desktop) 提供的社区汉化参考。发行包仅包含补丁及配套文件，需另行安装 GitHub Desktop。
