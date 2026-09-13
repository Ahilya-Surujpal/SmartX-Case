namespace SmartX.Api.Models;
// Represents a registered IoT sensor and its deployment information.
public class Sensor
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string MacAddress { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;

    public string Status { get; set; } = "Online";

    public DateTime LastSeen { get; set; }

    public string Description { get; set; } = string.Empty;
}