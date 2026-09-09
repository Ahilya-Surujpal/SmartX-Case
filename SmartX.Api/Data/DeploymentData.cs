using SmartX.Api.Models;

namespace SmartX.Api.Data;

public static class DeploymentData
{
    public static List<DeploymentNode> Nodes { get; } =
    [
        new DeploymentNode
        {
            Id = 1,
            Name = "Smart-X Central Gateway",
            Level = "Facility",
            ParentNodeId = null,
            Location = "Smart-X Main Facility"
        },

        new DeploymentNode
        {
            Id = 2,
            Name = "Hydroponic Farm",
            Level = "Zone",
            ParentNodeId = 1,
            Location = "Hydroponic Farm"
        },

        new DeploymentNode
        {
            Id = 3,
            Name = "Hydroponic Zone A",
            Level = "Sub-Zone",
            ParentNodeId = 2,
            Location = "Hydroponic Farm - Zone A"
        },

        new DeploymentNode
        {
            Id = 4,
            Name = "Temperature Node A01",
            Level = "Node",
            ParentNodeId = 3,
            Location = "Hydroponic Farm - Zone A"
        },

        new DeploymentNode
        {
            Id = 5,
            Name = "Moisture Node A01",
            Level = "Node",
            ParentNodeId = 3,
            Location = "Hydroponic Farm - Zone A"
        },

        new DeploymentNode
        {
            Id = 6,
            Name = "Facility Zone B",
            Level = "Zone",
            ParentNodeId = 1,
            Location = "Facility - Zone B"
        },

        new DeploymentNode
        {
            Id = 7,
            Name = "Power Node B02",
            Level = "Node",
            ParentNodeId = 6,
            Location = "Facility - Zone B"
        }
    ];
}