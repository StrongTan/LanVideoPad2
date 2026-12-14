namespace LanVideoPad2.Core;

public static class AdbDeviceParser
{
    public static IReadOnlyList<AndroidDevice> Parse(string? adbOutput)
    {
        if (string.IsNullOrWhiteSpace(adbOutput))
        {
            return Array.Empty<AndroidDevice>();
        }

        var devices = new List<AndroidDevice>();
        foreach (var rawLine in adbOutput.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries))
        {
            var line = rawLine.Trim();
            if (line.Length == 0 || line.StartsWith("List of devices", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var separator = line.IndexOfAny([' ', '\t']);
            if (separator < 0)
            {
                var serialOnly = line.Trim();
                if (serialOnly.Length > 0)
                {
                    devices.Add(new AndroidDevice(serialOnly, DeviceStatus.Unknown, string.Empty));
                }
                continue;
            }

            var serial = line[..separator].Trim();
            var details = line[separator..].Trim();
            var statusText = details.Split([' ', '\t'], StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();

            var status = statusText switch
            {
                "device" => DeviceStatus.Device,
                "unauthorized" => DeviceStatus.Unauthorized,
                "offline" => DeviceStatus.Offline,
                _ => DeviceStatus.Unknown
            };

            var description = details;
            devices.Add(new AndroidDevice(serial, status, description));
        }

        return devices;
    }
}
