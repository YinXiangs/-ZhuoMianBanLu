# 禾音下载工具源码

Downloader.cs 提供 Windows 保存位置对话框。MergeCore.cs 和 PartHashes.cs 负责逐卷下载、识别嵌套的第 12 卷、合并、续接及 SHA-256 校验。应用使用 .NET Framework 4.8。网站下载的工具 ZIP 自带当前公开仓库名。

publisher/Prepare.cs 是发布者使用的 Windows 附件整理工具。release-assets.csv 列出了全部 22 个发布附件及其字节数和 SHA-256。wrappers.zip 保存原分卷的 ZIP 头尾和第 12 卷合并入口，用来从完整包恢复原版分卷。
