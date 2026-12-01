# 禾音邮局 · GitHub Pages 下载站

适用于禾音 2.3.5 至 2.4.0，共 7 个版本。本站是静态 HTML、CSS 和 JavaScript，无需构建。下载站源码 ZIP 只包含网页、图标和工具。公开下载的安装包放在自己的 GitHub Releases。

## 第一步　上传网页

1. 在 GitHub 中新建一个公开仓库。
2. 解压下载站源码 ZIP，把里面的文件和文件夹放到仓库 main 分支根目录，确保首页位于根目录的 index.html。
3. 打开仓库 Settings → Pages，选择 Deploy from a branch，指定 main 和 / (root)，保存。发布完成后，从同一页面打开网站。使用默认 github.io 地址时，无须填写仓库名。

## 第二步　整理安装包

在 Windows 10/11 x64 上，把手头的安装 ZIP 放在同一文件夹，无需解压。可使用已经合并好的 6.17 GB 完整 ZIP，或使用 14 个原始分卷。再放入两种 2.4.0 联网包与六个旧版 ZIP。

双击发布工具目录里的 Prepare-Releases.exe，选择上面的原始 ZIP 文件夹。它会在其中创建 GitHub-Releases，按版本建立子目录，生成适合 GitHub 的英文文件名并校验 SHA-256。保留工具旁边的 release-assets.csv 和 wrappers.zip。

如果只有完整 ZIP，工具会按原格式重新生成 14 个分卷，约需额外 6.2 GB 磁盘空间。如果已有分卷，在支持硬链接的磁盘上会复用文件数据。缺少的版本可以补齐后再次运行。只准备了部分版本时，相应附件上传前，其他下载入口仍不可用。

## 第三步　上传 Release 附件

在仓库 Releases → Draft a new release 中使用与文件夹同名的标签。将该文件夹内的 ZIP 拖入附件区并发布该 Release。不要把版本文件夹再压成一个 ZIP。共 7 个标签。

| 标签 | 附件 |
| --- | --- |
| v2.4.0 | 14 个分卷、Heyin-2.4.0-online.zip、Heyin-2.4.0-lite.zip，共 16 个 |
| v2.3.9.1、v2.3.9、v2.3.8、v2.3.7、v2.3.6、v2.3.5 | 各上传对应的 Heyin-版本号-setup.zip |

GitHub 规定每个 Release 附件必须小于 2 GiB，因此完整包通过 14 个分卷发布。上传完成后，访客在首页点「下载完整包」，解压下载工具并运行，它会自动取齐、合并并校验所有分卷。访客也可以直接点击所需分卷或历史版本。GitHub 会自动附带 Source code (zip)，访客应使用网站上的安装包按钮。

## 可选设置与核对

使用自定义域名或将安装包放在另一个公开仓库时，修改 config.js 的 repository，比如 "你的用户名/你的仓库名"。在本地预览时也可以使用这个设置。在浏览器双击 HTML 能查看页面布局，用 HTTP 服务可测试完整工具下载。

完整 ZIP 为 6,170,147,175 字节，SHA-256 为 586837a6ca8dd6722eb20e890f099b4b9d9f85655674b2bc4abd50442e9b9f23。网站不会要求填写 DeepSeek 密钥。

GitHub 官方文档：
https://docs.github.com/en/pages/getting-started-with-github-pages/configuring-a-publishing-source-for-your-github-pages-site
https://docs.github.com/en/repositories/releasing-projects-on-github/about-releases
