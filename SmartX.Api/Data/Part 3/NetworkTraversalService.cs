
using SmartX.Api.Models;

namespace SmartX.Api.Data.Part3;

// Uses Breadth-First Search (BFS) to identify reachable
// and disconnected devices within the Smart-X mesh network.
public class NetworkTraversalService
{
    private readonly NetworkGraphService _graphService;

    public NetworkTraversalService(NetworkGraphService graphService)
    {
        _graphService = graphService
            ?? throw new ArgumentNullException(nameof(graphService));
    }

    // Finds all nodes reachable from a selected starting node.
    public List<NetworkNode> GetReachableNodes(string startNodeId)
    {
        if (string.IsNullOrWhiteSpace(startNodeId))
            throw new ArgumentException(
                "Starting node ID cannot be empty.",
                nameof(startNodeId));

        try
        {
            var startingNode = _graphService.GetNode(startNodeId);

            if (startingNode == null)
                throw new KeyNotFoundException(
                    $"Network node '{startNodeId}' was not found.");

            var visited = new HashSet<string>();
            var queue = new Queue<string>();
            var reachableNodes = new List<NetworkNode>();

            visited.Add(startNodeId);
            queue.Enqueue(startNodeId);

            while (queue.Count > 0)
            {
                string currentNodeId = queue.Dequeue();

                var currentNode = _graphService.GetNode(currentNodeId);

                if (currentNode != null)
                    reachableNodes.Add(currentNode);

                var neighbours =
                    _graphService.GetNeighbours(currentNodeId);

                foreach (var neighbour in neighbours)
                {
                    if (visited.Add(neighbour.NodeId))
                    {
                        queue.Enqueue(neighbour.NodeId);
                    }
                }
            }

            return reachableNodes;
        }
        catch (KeyNotFoundException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                "An error occurred while traversing the mesh network.",
                ex);
        }
    }

    // Identifies nodes that cannot be reached from the starting node.
    public List<NetworkNode> GetDisconnectedNodes(string startNodeId)
    {
        try
        {
            var reachableNodes = GetReachableNodes(startNodeId);

            var reachableIds = reachableNodes
                .Select(node => node.NodeId)
                .ToHashSet();

            return _graphService.GetNodes()
                .Where(node => !reachableIds.Contains(node.NodeId))
                .ToList();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                "Unable to identify disconnected network nodes.",
                ex);
        }
    }
}
