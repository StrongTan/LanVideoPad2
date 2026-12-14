# Windows 桌面版运行指南

本文面向第一次在 Windows 电脑上运行 LanVideoPad2 桌面 MVP 的使用者。它说明如何准备开发环境、连接 Android 手机、启动投屏和验证本地打卡记录。

> 当前版本是开发阶段 MVP，不是安装包。打卡按钮只在本机写入演示记录，不会连接考勤服务器，也不会替你操作手机中的第三方打卡应用。投屏需要用户在手机上开启 USB 调试并亲自授权。

## 1. 准备电脑

需要：

- Windows 10 或 Windows 11（64 位）。
- Git，用于克隆仓库；也可以从 GitHub 下载 ZIP 后解压。
- 与项目目标框架匹配的 .NET 11 SDK。可从 [.NET 官方下载页](https://dotnet.microsoft.com/download)安装 SDK；仅安装 Runtime 不够。
- USB 数据线和一台 Android 手机。

安装完成后打开 PowerShell，确认 .NET SDK 可用：

```powershell
dotnet --list-sdks
```

输出中应有 `11.x` SDK。项目使用 `net11.0-windows`，如果本机 SDK 太旧，构建会报告缺少目标框架。

## 2. 获取仓库

在 PowerShell 中执行：

```powershell
git clone https://github.com/StrongTan/LanVideoPad2.git
cd LanVideoPad2
```

如果要测试尚未合并的桌面 MVP 分支：

```powershell
git switch feature/wpf-mvp
```

若该分支已合并或删除，直接留在 `main` 并拉取最新版本：

```powershell
git switch main
git pull
```

也可以在 GitHub 仓库页面选择 **Code > Download ZIP**，解压后在 PowerShell 中 `cd` 到包含 `LanVideoPad2.slnx` 的目录。

## 3. 安装 scrcpy 和 ADB

应用不附带 ADB 或 scrcpy，也不会自动下载它们。只从 [scrcpy 官方发布页](https://github.com/Genymobile/scrcpy/releases/latest)下载 Windows ZIP 并解压。不要从第三方软件下载站获取可执行文件。

建议解压到：

```text
%LOCALAPPDATA%\AndroidMirror\scrcpy
```

例如完整路径通常类似：

```text
C:\Users\<你的 Windows 用户名>\AppData\Local\AndroidMirror\scrcpy
```

确认这个目录直接包含以下两个文件（以及 ZIP 中的其他官方文件）：

```text
adb.exe
scrcpy.exe
```

若解压在别处，在当前 PowerShell 窗口设置工具目录，例如：

```powershell
$env:LANVIDEOPAD2_TOOLS = "D:\Tools\scrcpy"
```

该设置只对当前 PowerShell 窗口及其启动的程序有效。之后如果从开始菜单、资源管理器或其他终端启动应用，应改用默认目录，或在 Windows“环境变量”设置中将 `LANVIDEOPAD2_TOOLS` 配为用户环境变量，然后重新打开终端。

## 4. 连接并授权手机

1. 用支持数据传输的 USB 线连接手机并解锁屏幕。
2. 在手机“设置 > 关于手机”中找到“版本号/内部版本号”，按手机提示多次点击以启用开发者选项；不同厂商菜单名称可能不同。
3. 在“开发者选项”中开启“USB 调试”。
4. 在 PowerShell 中切换到工具目录，并检查设备：

   ```powershell
   cd "$env:LOCALAPPDATA\AndroidMirror\scrcpy"
   .\adb.exe devices -l
   ```

5. 手机出现“允许 USB 调试吗？”提示时，核对授权对象后选择允许。不要开启 OEM 解锁，也不需要 root。
6. 再运行一次 `.\adb.exe devices -l`。目标设备状态应为 `device`。若显示 `unauthorized`，解锁手机并处理授权弹窗；若没有设备，先检查数据线、USB 口和驱动。
7. 建议先直接验证 scrcpy：

   ```powershell
   .\scrcpy.exe --no-audio
   ```

   能看到手机画面并可操作后，关闭 scrcpy 窗口继续启动 LanVideoPad2。

Windows 仍无法识别手机时，再从手机厂商官方支持页安装 USB/ADB 驱动；也可参考 [Android 官方 OEM 驱动索引](https://developer.android.com/studio/run/oem-usb)。

## 5. 构建并启动桌面应用

在仓库根目录（即 `LanVideoPad2.slnx` 所在目录）运行：

```powershell
dotnet build .\LanVideoPad2.slnx
dotnet run --project .\src\LanVideoPad2.App\LanVideoPad2.App.csproj
```

首次构建需要网络以恢复 .NET 依赖。成功时构建输出应显示 `Build succeeded` 且无错误；随后会打开 LanVideoPad2 窗口。

应用启动时会自动刷新设备。程序按以下顺序查找 `adb.exe` 和 `scrcpy.exe`：

1. `LANVIDEOPAD2_TOOLS` 环境变量指定的目录（如果设置了）。
2. `%LOCALAPPDATA%\AndroidMirror\scrcpy`。

## 6. 在窗口中完成一次流程

1. 在设备下拉框中检查目标设备。列表会显示 ADB 序列号；状态区域会显示 `device`、`unauthorized`、`offline` 或未知状态。
2. 如果列表不对，点击“刷新设备”。多台设备同时连接时，程序默认选中第一台已授权设备；请在下拉框里再次确认并选择你要操作的手机。
3. 只有状态为 `device` 的设备才能启动投屏。点击“启动投屏”后，程序会调用所选设备的 scrcpy，参数为 `-s "<设备序列号>" --no-audio`。scrcpy 会作为单独窗口打开，不嵌入 LanVideoPad2 窗口。
4. 点击“打卡”写入一条本机演示记录。成功后窗口显示本地时间和设备信息。
5. 记录保存在：

   ```text
   %LOCALAPPDATA%\LanVideoPad2\check-ins.json
   ```

   该文件仅是本地 MVP 数据，不代表已提交到任何考勤系统。当前实现会把设备序列号写在本机记录中；不要公开上传该文件。要清除演示记录，先退出应用，再删除这个文件。

注意：当前代码要求选中一台已授权设备才允许打卡，但不检查 scrcpy 是否已启动。因此“启动投屏”不是打卡的技术前置条件；若后续业务要求先投屏再打卡，需要再增加状态约束。

## 7. 验证测试

在仓库根目录运行核心自动化测试：

```powershell
dotnet run --project .\tests\LanVideoPad2.Tests\LanVideoPad2.Tests.csproj
```

成功时会输出：

```text
LanVideoPad2 core tests passed.
```

该测试覆盖 ADB 输出解析和本地打卡记录保存，不会连接真实手机，也不验证 Windows 图形界面或 scrcpy 进程。首次在具体电脑/手机上仍需按前述步骤做实机验收。

## 8. 常见问题

| 现象 | 处理 |
|---|---|
| 窗口提示找不到 `adb.exe` | 确认目录里有 `adb.exe`，并检查默认目录或 `LANVIDEOPAD2_TOOLS` 是否设置正确。 |
| 找不到 `scrcpy.exe` | 将官方 ZIP 完整解压到工具目录；检查环境变量是否指向包含 exe 的那一级目录。 |
| 设备列表为空 | 换可传数据的 USB 线或 USB 口；确认手机已解锁、USB 调试已开启；必要时安装官方 OEM 驱动。 |
| 状态是 `unauthorized` | 解锁手机并接受 USB 调试授权提示；没有提示时拔插 USB，或在手机开发者选项撤销 USB 调试授权后重新连接。 |
| 状态是 `offline` | 拔插数据线，在工具目录执行 `.\adb.exe kill-server` 后再执行 `.\adb.exe start-server`，然后回到应用点击“刷新设备”。 |
| 有多台手机，担心控制错设备 | 在应用下拉框选择目标后，核对序列号；序列号只在本机使用，不要发到公开 Issue。 |
| 能检测到设备但投屏启动失败 | 确认所选设备状态为 `device`、`scrcpy.exe` 路径正确；在 PowerShell 手动执行 `.\scrcpy.exe -s "<序列号>" --no-audio` 查看错误。 |
| 打卡记录写入失败 | 检查 `%LOCALAPPDATA%\LanVideoPad2` 是否可写，以及磁盘空间；保留错误信息用于排查。 |

## 9. 当前范围与未完成事项

- 当前版本面向 Windows；本项目尚未提供安装程序、自动更新器或签名发布包。
- 工具目录需由使用者安装官方 scrcpy ZIP；应用不会自动下载或更新 ADB/scrcpy。
- 打卡只是本地 JSON 演示，不含账号、考勤服务 API、重复打卡规则、重试或服务端确认。
- 本地设备序列号会写入打卡记录；不要将该文件或真实设备日志提交到公开仓库。
- 代码构建及核心逻辑测试可自动运行；每种 Windows/Android 组合仍要实机验证。
