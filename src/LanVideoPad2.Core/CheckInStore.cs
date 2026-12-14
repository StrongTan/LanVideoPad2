using System.Text.Json;

namespace LanVideoPad2.Core;

public sealed class CheckInStore
{
    private readonly string _filePath;

    public CheckInStore(string filePath)
    {
        _filePath = filePath;
    }

    public IReadOnlyList<CheckInRecord> Load()
    {
        if (!File.Exists(_filePath))
        {
            return Array.Empty<CheckInRecord>();
        }

        var json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<List<CheckInRecord>>(json) ?? [];
    }

    public CheckInRecord Add(string deviceSerial)
    {
        var records = Load().ToList();
        var record = new CheckInRecord(DateTimeOffset.Now, deviceSerial);
        records.Add(record);

        var directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var json = JsonSerializer.Serialize(records, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_filePath, json);
        return record;
    }
}
