namespace LanVideoPad2.Core;

public enum DeviceStatus
{
    Device,
    Unauthorized,
    Offline,
    Unknown
}

public sealed record AndroidDevice(string Serial, DeviceStatus Status, string Description)
{
    public bool IsReady => Status == DeviceStatus.Device;
}

public sealed record CheckInRecord(DateTimeOffset CreatedAt, string DeviceSerial);
