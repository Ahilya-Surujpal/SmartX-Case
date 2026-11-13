
using SmartX.Api.Models;
using SmartX.Api.Services;

namespace SmartX.Api.Data.Part3;

// Builds the initial Smart-X mesh using the registered sensors
// and a separate central gateway.
public class NetworkTopologySeeder
{
    private const string GatewayNodeId = "GATEWAY-01";

    private readonly NetworkGraphService _graphService;
    private readonly SensorService _sensorService;

    public NetworkTopologySeeder(
        NetworkGraphService graphService,
        SensorService sensorService)
    {
        _graphService = graphService
            ?? throw new ArgumentNullException(nameof(graphService));

        _sensorService = sensorService
            ?? throw new ArgumentNullException(nameof(sensorService));
    }

    // Creates the gateway, imports registered sensors and
    // establishes simulated wireless mesh connections.
    public void SeedNetwork()
    {
        try
        {
            CreateGateway();

            var sensors = _sensorService.GetAllSensors();

            if (sensors == null || sensors.Count == 0)
            {
                return;
            }

            var sensorNodes = new List<NetworkNode>();

            foreach (var sensor in sensors)
            {
                string nodeId = $"SENSOR-{sensor.Id}";

                if (_graphService.GetNode(nodeId) == null)
                {
                    _graphService.AddNode(new NetworkNode
                    {
                        NodeId = nodeId,
                        Name = sensor.Name,
                        SensorId = sensor.Id,
                        MacAddress = sensor.MacAddress,
                        NodeType = "Sensor",
                        Status = sensor.Status,
                        Location = sensor.Location,
                        LastSeen = sensor.LastSeen
                    });
                }

                var networkNode = _graphService.GetNode(nodeId);

                if (networkNode != null)
                {
                    sensorNodes.Add(networkNode);
                }
            }

            CreateMeshConnections(sensorNodes);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                "Unable to initialise the Smart-X mesh network.",
                ex);
        }
    }

    // Adds a separate gateway node to the network.
    private void CreateGateway()
    {
        if (_graphService.GetNode(GatewayNodeId) != null)
        {
            return;
        }

        _graphService.AddNode(new NetworkNode
        {
            NodeId = GatewayNodeId,
            Name = "Smart-X Central Gateway",
            SensorId = null,
            MacAddress = "02:00:00:00:00:01",
            NodeType = "Gateway",
            Status = "Online",
            Location = "Central Control Room",
            LastSeen = DateTime.UtcNow
        });
    }

    // Creates multiple wireless paths so sensors can relay
    // telemetry through alternative devices.
    private void CreateMeshConnections(
        List<NetworkNode> sensorNodes)
    {
        if (sensorNodes.Count == 0)
        {
            return;
        }

        var gatewayLinks = new List<int>
        {
            0,
            sensorNodes.Count / 2
        };

        foreach (int index in gatewayLinks.Distinct())
        {
            var sensor = sensorNodes[index];

            AddConnectionIfMissing(
                $"LINK-{GatewayNodeId}-{sensor.NodeId}",
                GatewayNodeId,
                sensor.NodeId,
                1.20 + (index * 0.15),
                95);
        }

        // Connect each sensor to the next sensor, forming
        // a ring that provides alternative communication paths.
        for (int i = 0; i < sensorNodes.Count - 1; i++)
        {
            AddConnectionIfMissing(
                $"LINK-{sensorNodes[i].NodeId}-{sensorNodes[i + 1].NodeId}",
                sensorNodes[i].NodeId,
                sensorNodes[i + 1].NodeId,
                0.80 + (i * 0.20),
                88 - (i * 2));
        }

        // Close the ring between the final and first sensors.
        if (sensorNodes.Count > 2)
        {
            var first = sensorNodes[0];
            var last = sensorNodes[^1];

            AddConnectionIfMissing(
                $"LINK-{last.NodeId}-{first.NodeId}",
                last.NodeId,
                first.NodeId,
                1.35,
                84);
        }

        // Add cross-links to create additional mesh routes.
        for (int i = 0; i < sensorNodes.Count - 2; i++)
        {
            AddConnectionIfMissing(
                $"LINK-{sensorNodes[i].NodeId}-{sensorNodes[i + 2].NodeId}",
                sensorNodes[i].NodeId,
                sensorNodes[i + 2].NodeId,
                1.05 + (i * 0.10),
                82 - (i * 2));
        }
    }

    // Adds a wireless connection only if it does not already exist.
    private void AddConnectionIfMissing(
        string connectionId,
        string fromNodeId,
        string toNodeId,
        double energyCost,
        int signalStrength)
    {
        bool alreadyExists = _graphService
            .GetConnections()
            .Any(connection =>
                connection.ConnectionId == connectionId);

        if (alreadyExists)
        {
            return;
        }

        _graphService.AddConnection(new NetworkConnection
        {
            ConnectionId = connectionId,
            FromNodeId = fromNodeId,
            ToNodeId = toNodeId,
            EnergyCost = energyCost,
            IsActive = true,
            SignalStrength = signalStrength,
            LastUpdated = DateTime.UtcNow
        });
    }
}
