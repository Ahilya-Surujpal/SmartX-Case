
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using SmartX.Api.Services;

namespace SmartX.Api.Data.Part3;

public static class Part3ServiceExtensions
{
    // Registers all services required by Part 3.
    public static IServiceCollection AddPart3Services(
        this IServiceCollection services)
    {
        services.AddSingleton<TelemetryAvlTreeService>();
        services.AddSingleton<NetworkGraphService>();
        services.AddSingleton<NetworkTraversalService>();
        services.AddSingleton<NetworkRoutingService>();
        services.AddSingleton<NetworkTopologySeeder>();

        return services;
    }

    // Initialises the mesh network after the application is built.
    public static WebApplication InitialisePart3Network(
        this WebApplication app)
    {
        try
        {
            var seeder = app.Services
                .GetRequiredService<NetworkTopologySeeder>();

            seeder.SeedNetwork();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                "Smart-X Part 3 network initialisation failed.",
                ex);
        }

        return app;
    }

    // Maps all Part 3 API endpoints.
    public static WebApplication MapPart3Endpoints(
        this WebApplication app)
    {
        // Retrieves historical telemetry within a timestamp range.
        app.MapGet("/api/telemetry/history", (
            DateTime startTime,
            DateTime endTime,
            int? sensorId,
            TelemetryService telemetryService) =>
        {
            try
            {
                if (startTime > endTime)
                {
                    return Results.BadRequest(new
                    {
                        message = "Start time cannot be later than end time."
                    });
                }

                var readings = telemetryService.GetHistoricalReadings(
                    startTime,
                    endTime,
                    sensorId);

                return Results.Ok(new
                {
                    startTime,
                    endTime,
                    sensorId,
                    totalReadings = readings.Count,
                    readings
                });
            }
            catch (Exception ex)
            {
                return Results.Problem(
                    title: "Historical telemetry query failed.",
                    detail: ex.Message,
                    statusCode: StatusCodes.Status500InternalServerError);
            }
        });

        // Retrieves the total number of indexed telemetry readings.
        app.MapGet("/api/telemetry/history/count", (
            TelemetryService telemetryService) =>
        {
            try
            {
                return Results.Ok(new
                {
                    totalIndexedReadings =
                        telemetryService.GetHistoricalReadingCount()
                });
            }
            catch (Exception ex)
            {
                return Results.Problem(
                    title: "Unable to retrieve the historical reading count.",
                    detail: ex.Message,
                    statusCode: StatusCodes.Status500InternalServerError);
            }
        });

        // Retrieves all nodes in the mesh network.
        app.MapGet("/api/network/nodes", (
            NetworkGraphService graphService) =>
        {
            try
            {
                var nodes = graphService.GetNodes();

                return Results.Ok(new
                {
                    totalNodes = nodes.Count,
                    nodes
                });
            }
            catch (Exception ex)
            {
                return Results.Problem(
                    title: "Unable to retrieve network nodes.",
                    detail: ex.Message,
                    statusCode: StatusCodes.Status500InternalServerError);
            }
        });

        // Retrieves all wireless connections.
        app.MapGet("/api/network/connections", (
            NetworkGraphService graphService) =>
        {
            try
            {
                var connections = graphService.GetConnections();

                return Results.Ok(new
                {
                    totalConnections = connections.Count,
                    activeConnections = connections.Count(c => c.IsActive),
                    connections
                });
            }
            catch (Exception ex)
            {
                return Results.Problem(
                    title: "Unable to retrieve network connections.",
                    detail: ex.Message,
                    statusCode: StatusCodes.Status500InternalServerError);
            }
        });

        // Uses BFS to identify nodes reachable from a starting node.
        app.MapGet("/api/network/traversal/{startNodeId}", (
            string startNodeId,
            NetworkTraversalService traversalService) =>
        {
            try
            {
                var reachableNodes =
                    traversalService.GetReachableNodes(startNodeId);

                return Results.Ok(new
                {
                    startNodeId,
                    traversalMethod = "Breadth-First Search (BFS)",
                    totalReachableNodes = reachableNodes.Count,
                    reachableNodes
                });
            }
            catch (KeyNotFoundException ex)
            {
                return Results.NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return Results.Problem(
                    title: "Network traversal failed.",
                    detail: ex.Message,
                    statusCode: StatusCodes.Status500InternalServerError);
            }
        });

        // Identifies nodes disconnected from the selected starting node.
        app.MapGet("/api/network/disconnected/{startNodeId}", (
            string startNodeId,
            NetworkTraversalService traversalService) =>
        {
            try
            {
                var disconnectedNodes =
                    traversalService.GetDisconnectedNodes(startNodeId);

                return Results.Ok(new
                {
                    startNodeId,
                    totalDisconnectedNodes = disconnectedNodes.Count,
                    disconnectedNodes
                });
            }
            catch (KeyNotFoundException ex)
            {
                return Results.NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return Results.Problem(
                    title: "Unable to identify disconnected nodes.",
                    detail: ex.Message,
                    statusCode: StatusCodes.Status500InternalServerError);
            }
        });

        // Uses Prim's algorithm to calculate a minimum spanning tree.
        app.MapGet("/api/network/mst/{startNodeId}", (
            string startNodeId,
            NetworkRoutingService routingService) =>
        {
            try
            {
                var minimumSpanningTree =
                    routingService.CalculateMinimumSpanningTree(startNodeId);

                double totalEnergyCost =
                    routingService.CalculateTotalEnergyCost(
                        minimumSpanningTree);

                return Results.Ok(new
                {
                    startNodeId,
                    algorithm = "Prim's Minimum Spanning Tree",
                    totalRoutes = minimumSpanningTree.Count,
                    totalEnergyCost,
                    routes = minimumSpanningTree
                });
            }
            catch (KeyNotFoundException ex)
            {
                return Results.NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return Results.Problem(
                    title: "Minimum spanning tree calculation failed.",
                    detail: ex.Message,
                    statusCode: StatusCodes.Status500InternalServerError);
            }
        });

        return app;
    }
}
