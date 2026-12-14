using System.Diagnostics;
using System.IO;
using System.Windows;
using LanVideoPad2.Core;

namespace LanVideoPad2.App;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private readonly CheckInStore _checkInStore;
    private IReadOnlyList<AndroidDevice> _devices = Array.Empty<AndroidDevice>();

    public MainWindow()
    {
        InitializeComponent();
        var appData = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "LanVideoPad2");
        _checkInStore = new CheckInStore(Path.Combine(appData, "check-ins.json"));
        Loaded += (_, _) => RefreshDevices();
    }

    private async void RefreshDevices_Click(object sender, RoutedEventArgs e)
    {
        await RefreshDevicesAsync();
    }

    private async void RefreshDevices()
    {
        await RefreshDevicesAsync();
    }

    private async Task RefreshDevicesAsync()
    {
        var toolDirectory = GetToolDirectory();
        var adbPath = Path.Combine(toolDirectory, "adb.exe");
        if (!File.Exists(adbPath))
        {
            StatusText.Text = $"未找到 ADB：{adbPath}\r\n请先下载官方 scrcpy Windows 包并解压到此目录。";
            DeviceComboBox.ItemsSource = null;
            return;
        }

        try
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = adbPath,
                Arguments = "devices -l",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using var process = Process.Start(startInfo);
            if (process is null)
            {
                throw new InvalidOperationException("无法启动 ADB。");
            }

            var output = await process.StandardOutput.ReadToEndAsync();
            var error = await process.StandardError.ReadToEndAsync();
            await process.WaitForExitAsync();

            _devices = AdbDeviceParser.Parse(output);
            DeviceComboBox.ItemsSource = _devices;
            if (_devices.Count > 0)
            {
                var ready = _devices.FirstOrDefault(device => device.IsReady);
                DeviceComboBox.SelectedItem = ready ?? _devices[0];
            }

            StatusText.Text = string.IsNullOrWhiteSpace(error)
                ? FormatDevices(_devices)
                : $"{FormatDevices(_devices)}\r\nADB 错误：{error.Trim()}";
        }
        catch (Exception exception)
        {
            StatusText.Text = $"设备检测失败：{exception.Message}";
        }
    }

    private void StartMirror_Click(object sender, RoutedEventArgs e)
    {
        if (DeviceComboBox.SelectedItem is not AndroidDevice device)
        {
            StatusText.Text = "请先连接并选择一台已授权的设备。";
            return;
        }

        if (!device.IsReady)
        {
            StatusText.Text = $"{device.Serial} 当前状态为 {device.Status}，请解锁手机并允许 USB 调试授权。";
            return;
        }

        var toolDirectory = GetToolDirectory();
        var scrcpyPath = Path.Combine(toolDirectory, "scrcpy.exe");
        if (!File.Exists(scrcpyPath))
        {
            StatusText.Text = $"未找到 scrcpy：{scrcpyPath}";
            return;
        }

        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = scrcpyPath,
                Arguments = $"-s \"{device.Serial}\" --no-audio",
                UseShellExecute = true
            });
            StatusText.Text = $"正在投屏：{device.Serial}\r\n{device.Description}";
        }
        catch (Exception exception)
        {
            StatusText.Text = $"启动投屏失败：{exception.Message}";
        }
    }

    private void CheckIn_Click(object sender, RoutedEventArgs e)
    {
        if (DeviceComboBox.SelectedItem is not AndroidDevice device || !device.IsReady)
        {
            StatusText.Text = "打卡失败：请先选择一台已授权的设备。";
            return;
        }

        var record = _checkInStore.Add(device.Serial);
        StatusText.Text = $"打卡成功\r\n时间：{record.CreatedAt:yyyy-MM-dd HH:mm:ss}\r\n设备：{device.Description}";
    }

    private static string GetToolDirectory()
    {
        var configured = Environment.GetEnvironmentVariable("LANVIDEOPAD2_TOOLS");
        if (!string.IsNullOrWhiteSpace(configured))
        {
            return configured;
        }

        return Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "AndroidMirror",
            "scrcpy");
    }

    private static string FormatDevices(IReadOnlyList<AndroidDevice> devices)
    {
        if (devices.Count == 0)
        {
            return "未发现设备。请检查数据线、USB 调试和手机授权。";
        }

        return string.Join("\r\n", devices.Select(device =>
            $"- {device.Serial}: {device.Status} | {device.Description}"));
    }
}