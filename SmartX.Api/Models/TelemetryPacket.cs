namespace SmartX.Api.Models;

public class TelemetryPacket<T>
{
    public int SensorId { get; set; }

    public string SensorName { get; set; } = string.Empty;

    public T Value { get; set; } = default!;

    public DateTime Timestamp { get; set; }

    public string Unit { get; set; } = string.Empty;
}