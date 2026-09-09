namespace SmartX.Api.Models;

public class DeploymentNode
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Level { get; set; } = string.Empty;

    public int? ParentNodeId { get; set; }

    public string Location { get; set; } = string.Empty;
}