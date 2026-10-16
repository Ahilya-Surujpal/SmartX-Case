
namespace SmartX.Api.Models;

// This represents a command sent to a Smart-X device.
public class DeviceCommand
{
    public int Id { get; set; }

    public int SensorId { get; set; }

    public string DeviceName { get; set; } = string.Empty;

    public string MacAddress { get; set; } = string.Empty;

    public string CommandType { get; set; } = string.Empty;

    public string Value { get; set; } = string.Empty;

    public string Status { get; set; } = "Pending";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? ExecutedAt { get; set; }

    public string? Message { get; set; }
}
