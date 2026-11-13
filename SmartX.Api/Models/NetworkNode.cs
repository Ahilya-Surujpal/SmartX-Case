
namespace SmartX.Api.Models;

// Represents a sensor or gateway within the Smart-X mesh network.
public class NetworkNode
{
    // Unique identifier within the mesh network.
    public string NodeId { get; set; } = string.Empty;

    // Display name of the network node.
    public string Name { get; set; } = string.Empty;

    // Links this node to an existing registered sensor.
    // Gateways can have a null SensorId.
    public int? SensorId { get; set; }

    // MAC address of the sensor, where applicable.
    public string MacAddress { get; set; } = string.Empty;

    // Identifies whether the node is a Gateway or Sensor.
    public string NodeType { get; set; } = "Sensor";

    // Current operational status of the node.
    public string Status { get; set; } = "Online";

    // Physical deployment location.
    public string Location { get; set; } = string.Empty;

    // Indicates when the node was last detected.
    public DateTime LastSeen { get; set; }
}
