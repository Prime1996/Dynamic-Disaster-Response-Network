using System;
using System.Collections.Generic;
using System.Linq;
using DisasterResponseNetwork.Models;
using DisasterResponseNetwork.Core;

namespace DisasterResponseNetwork.Algorithms
{
 public class DijkstraAlgorithm
 {
 public static DijkstraResult FindShortestPath(Graph graph, string sourceId, string targetId)
 {
 if (graph == null)
 throw new ArgumentNullException(nameof(graph));

 var sourceNode = graph.GetNode(sourceId);
 var targetNode = graph.GetNode(targetId);

 if (sourceNode == null)
 throw new ArgumentException($"Source node {sourceId} not found");
 if (targetNode == null)
 throw new ArgumentException($"Target node {targetId} not found");

 var distances = new Dictionary<string, double>();
 var previous = new Dictionary<string, string?>();
 var visited = new HashSet<string>();
 var priorityQueue = new SortedSet<(double Distance, string NodeId)>();

 foreach (var node in graph.Nodes)
 {
 distances[node.Id] = node.Id == sourceId ?0 : double.MaxValue;
 previous[node.Id] = null;
 }

 priorityQueue.Add((0, sourceId));

 while (priorityQueue.Count >0)
 {
 var current = priorityQueue.Min;
 priorityQueue.Remove(current);
 var currentNodeId = current.NodeId;

 if (visited.Contains(currentNodeId))
 continue;

 visited.Add(currentNodeId);

 if (currentNodeId == targetId)
 break;

 var outgoingEdges = graph.GetAvailableOutgoingEdges(currentNodeId);
 foreach (var edge in outgoingEdges)
 {
 var neighborId = edge.Target.Id;
 if (visited.Contains(neighborId))
 continue;

 var tentativeDistance = distances[currentNodeId] + edge.EffectiveWeight;
 if (tentativeDistance < distances[neighborId])
 {
 distances[neighborId] = tentativeDistance;
 previous[neighborId] = currentNodeId;
 priorityQueue.Add((tentativeDistance, neighborId));
 }
 }
 }

 var path = ReconstructPath(previous, sourceId, targetId);
 var totalDistance = distances[targetId];

 return new DijkstraResult
 {
 Path = path,
 TotalDistance = totalDistance == double.MaxValue ? -1 : totalDistance,
 IsPathFound = totalDistance != double.MaxValue
 };
 }

 public static Dictionary<string, DijkstraResult> FindAllShortestPaths(Graph graph, string sourceId)
 {
 if (graph == null)
 throw new ArgumentNullException(nameof(graph));

 var results = new Dictionary<string, DijkstraResult>();
 foreach (var node in graph.Nodes)
 {
 if (node.Id != sourceId)
 {
 results[node.Id] = FindShortestPath(graph, sourceId, node.Id);
 }
 }

 return results;
 }

 private static List<string> ReconstructPath(Dictionary<string, string?> previous, string sourceId, string targetId)
 {
 var path = new List<string>();
 var current = targetId;
 while (current != null)
 {
 path.Insert(0, current);
 current = previous[current];
 }

 if (path.Count ==0 || path[0] != sourceId)
 {
 return new List<string>();
 }

 return path;
 }

 public static DijkstraResult FindNearestStation(Graph graph, string disasterZoneId, NodeType stationType)
 {
 var stations = graph.GetEmergencyStations().Where(s => s.Type == stationType).ToList();
 if (!stations.Any())
 {
 return new DijkstraResult
 {
 Path = new List<string>(),
 TotalDistance = -1,
 IsPathFound = false
 };
 }

 DijkstraResult bestResult = null!;
 double shortestDistance = double.MaxValue;
 foreach (var station in stations)
 {
 var result = FindShortestPath(graph, station.Id, disasterZoneId);
 if (result.IsPathFound && result.TotalDistance < shortestDistance)
 {
 shortestDistance = result.TotalDistance;
 bestResult = result;
 }
 }

 return bestResult ?? new DijkstraResult
 {
 Path = new List<string>(),
 TotalDistance = -1,
 IsPathFound = false
 };
 }
 }

 public class DijkstraResult
 {
 public List<string> Path { get; set; } = new List<string>();
 public double TotalDistance { get; set; }
 public bool IsPathFound { get; set; }

 public string GetPathString(Graph graph)
 {
 if (!IsPathFound || Path.Count ==0)
 return "No path found";

 var nodeNames = Path.Select(nodeId => graph.GetNode(nodeId)?.Name ?? nodeId);
 return string.Join(" -> ", nodeNames);
 }

 public string GetPathIdsString()
 {
 if (!IsPathFound || Path.Count ==0)
 return "No path found";

 return string.Join(",", Path);
 }
 }
}