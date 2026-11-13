
using SmartX.Api.Models;

namespace SmartX.Api.Data.Part3;

// Calculates a Minimum Spanning Tree using Prim's algorithm.
// Offline devices are excluded from operational routing.
public class NetworkRoutingService
{
    private readonly NetworkGraphService _graphService;

    public NetworkRoutingService(NetworkGraphService graphService)
    {
        _graphService = graphService
            ?? throw new ArgumentNullException(nameof(graphService));
    }

    // Builds the minimum-energy spanning tree from a starting node.
    public List<NetworkConnection> CalculateMinimumSpanningTree(
        string startNodeId)
    {
        if (string.IsNullOrWhiteSpace(startNodeId))
        {
            throw new ArgumentException(
                "Starting node ID cannot be empty.",
                nameof(startNodeId));
        }

        try
        {
            var startingNode = _graphService.GetNode(startNodeId);

            if (startingNode == null)
            {
                throw new KeyNotFoundException(
                    $"Network node '{startNodeId}' was not found.");
            }

            if (startingNode.Status.Equals(
                "Offline",
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "An offline node cannot be used as a routing starting point.");
            }

            var minimumSpanningTree = new List<NetworkConnection>();

            var visited = new HashSet<string>();

            var priorityQueue =
                new PriorityQueue<NetworkConnection, double>();

            visited.Add(startNodeId);

            AddAvailableConnections(
                startNodeId,
                visited,
                priorityQueue);

            while (priorityQueue.Count > 0)
            {
                var connection = priorityQueue.Dequeue();

                string nextNodeId = visited.Contains(connection.FromNodeId)
                    ? connection.ToNodeId
                    : connection.FromNodeId;

                if (visited.Contains(nextNodeId))
                {
                    continue;
                }

                var nextNode = _graphService.GetNode(nextNodeId);

                if (nextNode == null ||
                    nextNode.Status.Equals(
                        "Offline",
                        StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                visited.Add(nextNodeId);

                minimumSpanningTree.Add(connection);

                AddAvailableConnections(
                    nextNodeId,
                    visited,
                    priorityQueue);
            }

            return minimumSpanningTree;
        }
        catch (KeyNotFoundException)
        {
            throw;
        }
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                "An error occurred while calculating the minimum spanning tree.",
                ex);
        }
    }

    // Adds active connections leading to operational, unvisited nodes.
    private void AddAvailableConnections(
        string nodeId,
        HashSet<string> visited,
        PriorityQueue<NetworkConnection, double> priorityQueue)
    {
        var connections =
            _graphService.GetActiveConnections(nodeId);

        foreach (var connection in connections)
        {
            string nextNodeId = connection.FromNodeId == nodeId
                ? connection.ToNodeId
                : connection.FromNodeId;

            if (visited.Contains(nextNodeId))
            {
                continue;
            }

            var nextNode = _graphService.GetNode(nextNodeId);

            if (nextNode == null ||
                nextNode.Status.Equals(
                    "Offline",
                    StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            priorityQueue.Enqueue(
                connection,
                connection.EnergyCost);
        }
    }

    // Calculates the total energy cost of the selected routes.
    public double CalculateTotalEnergyCost(
        List<NetworkConnection> connections)
    {
        ArgumentNullException.ThrowIfNull(connections);

        try
        {
            if (connections.Any(connection => connection == null))
            {
                throw new ArgumentException(
                    "The connection collection contains an invalid entry.",
                    nameof(connections));
            }

            return connections.Sum(
                connection => connection.EnergyCost);
        }
        catch (ArgumentException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                "Unable to calculate the total routing energy cost.",
                ex);
        }
    }
}
