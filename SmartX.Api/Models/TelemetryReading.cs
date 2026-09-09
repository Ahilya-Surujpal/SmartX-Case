namespace SmartX.Api.Models;

public class TelemetryReading
{
    public int SensorId { get; set; }

    public string SensorName { get; set; } = string.Empty;

    public object? Value { get; set; }

    public string DataType { get; set; } = string.Empty;

    public string Unit { get; set; } = string.Empty;

    public DateTime Timestamp { get; set; }
}