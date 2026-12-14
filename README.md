# LanVideoPad2

打卡项目。Windows 桌面 MVP 已包含 Android USB 投屏入口和本机打卡演示记录；真实考勤服务集成与不同设备的实机验证仍待完成。

## Android 投屏部署

新电脑连接新安卓手机的前置软件、USB 调试授权、机型识别、驱动和排障步骤见[部署方案](docs/投屏部署方案_新电脑与新手机.md)。通用启动脚本示例见 [`examples/Start-Mirror-Example.cmd`](examples/Start-Mirror-Example.cmd)。示例里的路径、设备序列号和启动参数均可按说明调整；没有包含任何旧手机的真实序列号。

## 给未来 AI 的部署指引

当需要在新电脑部署投屏时，先读上面的部署方案，再按以下顺序处理：

1. 先下载原始投屏软件：打开 [scrcpy 官方最新发布页](https://github.com/Genymobile/scrcpy/releases/latest)，按电脑架构下载 Windows ZIP 并解压。完整步骤见 [scrcpy 官方 Windows 文档](https://github.com/Genymobile/scrcpy/blob/master/doc/windows.md)。scrcpy 的 Windows 发布包包含 ADB，不要假定它已经安装，也不要从第三方站下载。
2. 如确实需要单独的 ADB，再从 [Android 官方 Platform-Tools 页面](https://developer.android.com/tools/releases/platform-tools)下载 Windows 包。只有 ADB 看不到手机时，才按 [Android 官方 OEM 驱动索引](https://developer.android.com/studio/run/oem-usb)查找厂商驱动。
3. 先在手机开启并授权 USB 调试，再运行 `.\adb.exe devices -l` 识别已授权设备；不要把示例中的占位符当成真实值，也不要将实际序列号写回公开文件。
4. 上传或运行设备专用脚本前，先检查脚本顶部标明的可替换字段，并让用户确认目标设备。

通常不需要按机型写专门代码。当前方案和示例仍需在实际目标手机上验证。

## 桌面 MVP

仓库现在包含一个 WPF 桌面应用入口：

- 自动读取已连接的 Android 设备状态。
- 区分已授权、未授权、离线和未知状态。
- 从官方 scrcpy 包启动投屏，并使用 `--no-audio`。
- 将打卡记录保存在本机 `%LOCALAPPDATA%\LanVideoPad2\check-ins.json`。

Windows 首次运行所需的 .NET SDK、scrcpy/ADB 下载、USB 授权、构建启动和故障排查步骤见[Windows 桌面版运行指南](docs/Windows桌面版运行指南.md)。

快速构建和启动：

```powershell
dotnet build LanVideoPad2.slnx
dotnet run --project src/LanVideoPad2.App
```

项目默认从 `%LOCALAPPDATA%\AndroidMirror\scrcpy` 查找 `adb.exe` 和 `scrcpy.exe`。
也可以设置 `LANVIDEOPAD2_TOOLS` 环境变量指向官方 scrcpy 解压目录。

运行核心测试：

```powershell
dotnet run --project tests/LanVideoPad2.Tests
```


