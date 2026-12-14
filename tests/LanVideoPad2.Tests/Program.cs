using LanVideoPad2.Core;

var parserOutput = """
List of devices attached
ABC123            device product:Pixel model:Pixel_8 device:tokay transport_id:1
DEF456            unauthorized transport_id:2
GHI789            offline transport_id:3
""";

var devices = AdbDeviceParser.Parse(parserOutput);
Assert(devices.Count == 3, "应解析出 3 台设备");
Assert(devices[0].Status == DeviceStatus.Device, "首台设备应为已授权");
Assert(devices[1].Status == DeviceStatus.Unauthorized, "第二台设备应为未授权");
Assert(devices[2].Status == DeviceStatus.Offline, "第三台设备应为离线");

var tempPath = Path.Combine(Path.GetTempPath(), $"LanVideoPad2-{Guid.NewGuid():N}", "check-ins.json");
var store = new CheckInStore(tempPath);
var record = store.Add("ABC123");
Assert(store.Load().Count == 1, "打卡记录应已保存");
Assert(record.DeviceSerial == "ABC123", "打卡记录应保留设备序列号");

Directory.Delete(Path.GetDirectoryName(tempPath)!, recursive: true);
Console.WriteLine("LanVideoPad2 core tests passed.");

static void Assert(bool condition, string message)
{
    if (!condition)
    {
        throw new InvalidOperationException(message);
    }
}
