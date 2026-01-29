# CI 构建说明

已在仓库中添加 GitHub Actions 工作流，路径为 `.github/workflows/build.yml`。

使用方法：

- 将包含本项目的仓库推送到 GitHub（例如到 `origin` 的 `main` 分支）。
- 推送后，进入仓库的 `Actions` 选项卡，会看到名为 `Build and publish AssistantDesktop (C#)` 的工作流。
- 在执行成功后，进入对应运行记录，展开 `Artifacts`，下载 `assistant-desktop-windows-x64` 压缩包，解压后即可在 `publish` 目录中找到可执行文件（已包含运行时）。

也可以在 GitHub 上手动触发：`Actions` → 选择工作流 → `Run workflow`。

注意：该工作流会生成一个针对 `win-x64` 的自包含可执行（较大）。如需其他架构或生成框架依赖包，请告知我我会调整工作流。
