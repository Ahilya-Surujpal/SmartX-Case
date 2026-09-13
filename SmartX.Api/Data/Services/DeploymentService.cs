using SmartX.Api.Data;
using SmartX.Api.Models;

namespace SmartX.Api.Services;
// Builds the deployment hierarchy by recursively traversing deployment nodes.
public class DeploymentService
{
    public List<string> BuildDeploymentHierarchy(int? parentNodeId = null)
    {
        var hierarchy = new List<string>();

        BuildHierarchyRecursive(parentNodeId, hierarchy, 0);

        return hierarchy;
    }

    public List<string> ValidateDeploymentTree()
    {
        var errors = new List<string>();

        var rootNodes = DeploymentData.Nodes
            .Where(node => node.ParentNodeId == null)
            .ToList();

        if (rootNodes.Count == 0)
        {
            errors.Add("The deployment tree must contain a root node.");
        }

        ValidateNodesRecursive(
            rootNodes,
            errors,
            new HashSet<int>());

        foreach (var node in DeploymentData.Nodes)
        {
            if (node.ParentNodeId.HasValue &&
                !DeploymentData.Nodes.Any(parent =>
                    parent.Id == node.ParentNodeId.Value))
            {
                errors.Add(
                    $"Node '{node.Name}' references a parent node that does not exist.");
            }
        }

        return errors;
    }

    
    private void BuildHierarchyRecursive(
        int? parentNodeId,
        List<string> hierarchy,
        int level)
    {
        var childNodes = DeploymentData.Nodes
            .Where(node => node.ParentNodeId == parentNodeId)
            .ToList();

        foreach (var node in childNodes)
        {
            hierarchy.Add(
                $"{new string('-', level * 2)}{node.Name}");

            BuildHierarchyRecursive(
                node.Id,
                hierarchy,
                level + 1);
        }
    }

    
    private void ValidateNodesRecursive(
        List<DeploymentNode> nodes,
        List<string> errors,
        HashSet<int> visitedNodes)
    {
        foreach (var node in nodes)
        {
            if (!visitedNodes.Add(node.Id))
            {
                errors.Add(
                    $"Circular or duplicate deployment reference detected for node '{node.Name}'.");
                continue;
            }

            if (string.IsNullOrWhiteSpace(node.Name))
            {
                errors.Add(
                    $"Deployment node with ID {node.Id} must have a name.");
            }

            if (string.IsNullOrWhiteSpace(node.Level))
            {
                errors.Add(
                    $"Deployment node '{node.Name}' must have a level.");
            }

            if (string.IsNullOrWhiteSpace(node.Location))
            {
                errors.Add(
                    $"Deployment node '{node.Name}' must have a location.");
            }

            var childNodes = DeploymentData.Nodes
                .Where(child => child.ParentNodeId == node.Id)
                .ToList();

            ValidateNodesRecursive(
                childNodes,
                errors,
                visitedNodes);
        }
    }
}