
using SmartX.Api.Models;

namespace SmartX.Api.Data.Part3;

// Manages the weighted, undirected Smart-X mesh network.
public class NetworkGraphService
{
    private readonly Dictionary<string, NetworkNode> _nodes = new();
    private readonly Dictionary<string, List<NetworkConnection>> _adjacencyList = new();
    private readonly List<NetworkConnection> _connections = new();
    private readonly object _lock = new();

    // Adds a new node to the network.
    public void AddNode(NetworkNode node)
    {
        ArgumentNullException.ThrowIfNull(node);

        if (string.IsNullOrWhiteSpace(node.NodeId))
            throw new ArgumentException("Node ID cannot be empty.");

        try
        {
            lock (_lock)
            {
                if (_nodes.ContainsKey(node.NodeId))
                    throw new InvalidOperationException(
                        $"Node {node.NodeId} already exists.");

                _nodes.Add(node.NodeId, node);
                _adjacencyList.Add(
                    node.NodeId,
                    new List<NetworkConnection>());
            }
        }
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            throw new InvalidOperationException(
                "Unable to add the network node.", ex);
        }
    }

    // Registers a newly created sensor and connects it to the mesh.
    public void AddSensorToMesh(NetworkNode sensorNode)
    {
        ArgumentNullException.ThrowIfNull(sensorNode);

        if (sensorNode.NodeType != "Sensor")
            throw new ArgumentException(
                "Only sensor nodes can use this registration method.");

        if (!sensorNode.SensorId.HasValue)
            throw new ArgumentException(
                "A sensor node must have a registered sensor ID.");

        try
        {
            lock (_lock)
            {
                AddNode(sensorNode);

                if (_nodes.ContainsKey("GATEWAY-01"))
                {
                    AddConnection(new NetworkConnection
                    {
                        ConnectionId =
                            $"LINK-GATEWAY-01-{sensorNode.NodeId}",
                        FromNodeId = "GATEWAY-01",
                        ToNodeId = sensorNode.NodeId,
                        EnergyCost = 1.20,
                        IsActive = true,
                        SignalStrength = 95,
                        LastUpdated = DateTime.UtcNow
                    });
                }

                var existingSensors = _nodes.Values
                    .Where(node =>
                        node.NodeType == "Sensor" &&
                        node.NodeId != sensorNode.NodeId &&
                        IsNodeOperational(node))
                    .OrderBy(node => node.NodeId)
                    .Take(2)
                    .ToList();

                int linkNumber = 1;

                foreach (var existingSensor in existingSensors)
                {
                    AddConnection(new NetworkConnection
                    {
                        ConnectionId =
                            $"LINK-{sensorNode.NodeId}-{existingSensor.NodeId}",
                        FromNodeId = sensorNode.NodeId,
                        ToNodeId = existingSensor.NodeId,
                        EnergyCost = 0.90 + (linkNumber * 0.15),
                        IsActive = true,
                        SignalStrength = 88 - (linkNumber * 3),
                        LastUpdated = DateTime.UtcNow
                    });

                    linkNumber++;
                }
            }
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                "Unable to register the sensor in the mesh network.", ex);
        }
    }

    // Adds a wireless connection between two existing nodes.
    public void AddConnection(NetworkConnection connection)
    {
        ArgumentNullException.ThrowIfNull(connection);

        if (string.IsNullOrWhiteSpace(connection.ConnectionId))
            throw new ArgumentException(
                "Connection ID cannot be empty.");

        if (connection.EnergyCost < 0 ||
            double.IsNaN(connection.EnergyCost) ||
            double.IsInfinity(connection.EnergyCost))
        {
            throw new ArgumentException(
                "Energy cost must be a valid non-negative value.");
        }

        if (connection.SignalStrength < 0 ||
            connection.SignalStrength > 100)
        {
            throw new ArgumentException(
                "Signal strength must be between 0 and 100.");
        }

        try
        {
            lock (_lock)
            {
                if (!_nodes.ContainsKey(connection.FromNodeId) ||
                    !_nodes.ContainsKey(connection.ToNodeId))
                {
                    throw new InvalidOperationException(
                        "Both network nodes must exist before connecting them.");
                }

                if (connection.FromNodeId == connection.ToNodeId)
                    throw new InvalidOperationException(
                        "A node cannot connect to itself.");

                if (_connections.Any(c =>
                    c.ConnectionId == connection.ConnectionId))
                {
                    throw new InvalidOperationException(
                        "Connection ID already exists.");
                }

                bool duplicateLink = _connections.Any(c =>
                    (c.FromNodeId == connection.FromNodeId &&
                     c.ToNodeId == connection.ToNodeId) ||
                    (c.FromNodeId == connection.ToNodeId &&
                     c.ToNodeId == connection.FromNodeId));

                if (duplicateLink)
                    throw new InvalidOperationException(
                        "A connection already exists between these nodes.");

                _connections.Add(connection);
                _adjacencyList[connection.FromNodeId].Add(connection);
                _adjacencyList[connection.ToNodeId].Add(connection);
            }
        }
        catch (Exception ex) when (
            ex is not ArgumentException &&
            ex is not InvalidOperationException)
        {
            throw new InvalidOperationException(
                "Unable to create the wireless connection.", ex);
        }
    }

    // Determines whether a node is eligible for network routing.
    private bool IsNodeOperational(NetworkNode node)
    {
        return !string.Equals(
            node.Status,
            "Offline",
            StringComparison.OrdinalIgnoreCase);
    }

    // Retrieves a network node by its unique ID.
    public NetworkNode? GetNode(string nodeId)
    {
        lock (_lock)
        {
            return _nodes.GetValueOrDefault(nodeId);
        }
    }

    // Retrieves all registered network nodes, including offline devices.
    public List<NetworkNode> GetNodes()
    {
        lock (_lock)
        {
            return _nodes.Values.ToList();
        }
    }

    // Retrieves all wireless connections for network diagnostics.
    public List<NetworkConnection> GetConnections()
    {
        lock (_lock)
        {
            return _connections.ToList();
        }
    }

    // Retrieves active connections that lead to operational nodes.
    public List<NetworkConnection> GetActiveConnections(string nodeId)
    {
        lock (_lock)
        {
            if (!_nodes.TryGetValue(nodeId, out var currentNode) ||
                !IsNodeOperational(currentNode))
            {
                return new List<NetworkConnection>();
            }

            if (!_adjacencyList.TryGetValue(
                nodeId, out var connections))
            {
                return new List<NetworkConnection>();
            }

            return connections
                .Where(connection =>
                    connection.IsActive &&
                    GetOppositeNode(connection, nodeId) is NetworkNode neighbour &&
                    IsNodeOperational(neighbour))
                .ToList();
        }
    }

    // Retrieves neighbouring nodes through active links only.
    public List<NetworkNode> GetNeighbours(string nodeId)
    {
        lock (_lock)
        {
            if (!_nodes.TryGetValue(nodeId, out var currentNode) ||
                !IsNodeOperational(currentNode))
            {
                return new List<NetworkNode>();
            }

            if (!_adjacencyList.TryGetValue(
                nodeId, out var connections))
            {
                return new List<NetworkNode>();
            }

            return connections
                .Where(connection => connection.IsActive)
                .Select(connection =>
                    GetOppositeNode(connection, nodeId))
                .Where(node =>
                    node != null && IsNodeOperational(node))
                .Cast<NetworkNode>()
                .DistinctBy(node => node.NodeId)
                .ToList();
        }
    }

    // Finds the node at the opposite end of a wireless connection.
    private NetworkNode? GetOppositeNode(
        NetworkConnection connection,
        string currentNodeId)
    {
        string oppositeNodeId =
            connection.FromNodeId == currentNodeId
                ? connection.ToNodeId
                : connection.FromNodeId;

        return _nodes.GetValueOrDefault(oppositeNodeId);
    }
}
