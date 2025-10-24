using System;
using System.Collections.Generic;
using System.Linq;
using DisasterResponseNetwork.Models;

namespace DisasterResponseNetwork.Core
{
 public class Graph
 {
 private readonly Dictionary<string, Node> _nodes;
 private readonly List<Edge> _edges;
 private readonly Dictionary<string, List<Edge>> _adjacencyList;

 public IReadOnlyCollection<Node> Nodes => _nodes.Values;
 public IReadOnlyCollection<Edge> Edges => _edges;

 public Graph()
 {
 _nodes = new Dictionary<string, Node>();
 _edges = new List<Edge>();
 _adjacencyList = new Dictionary<string, List<Edge>>();
 }

 public void AddNode(Node node)
 {
 if (node == null)
 throw new ArgumentNullException(nameof(node));

 if (_nodes.ContainsKey(node.Id))
 throw new InvalidOperationException($"Node with ID {node.Id} already exists");

 _nodes[node.Id] = node;
 _adjacencyList[node.Id] = new List<Edge>();
 }

 public void AddEdge(Edge edge, bool bidirectional = true)
 {
 if (edge == null)
 throw new ArgumentNullException(nameof(edge));

 if (!_nodes.ContainsKey(edge.Source.Id) || !_nodes.ContainsKey(edge.Target.Id))
 throw new InvalidOperationException("Both source and target nodes must exist in the graph");

 _edges.Add(edge);
 _adjacencyList[edge.Source.Id].Add(edge);

 if (bidirectional)
 {
 var reverseEdge = new Edge(edge.Target, edge.Source, edge.Weight, edge.Capacity, edge.NumberOfLanes);
 _edges.Add(reverseEdge);
 _adjacencyList[edge.Target.Id].Add(reverseEdge);
 }
 }

 public Node? GetNode(string nodeId)
 {
 return _nodes.TryGetValue(nodeId, out Node? node) ? node : null;
 }

 public List<Edge> GetOutgoingEdges(string nodeId)
 {
 return _adjacencyList.TryGetValue(nodeId, out List<Edge>? edges) ? edges : new List<Edge>();
 }

 public List<Edge> GetAvailableOutgoingEdges(string nodeId)
 {
 return GetOutgoingEdges(nodeId).Where(e => !e.IsBlocked).ToList();
 }

 public void SetRoadStatus(string sourceId, string targetId, bool isBlocked)
 {
 var edges = _edges.Where(e =>
 (e.Source.Id == sourceId && e.Target.Id == targetId) ||
 (e.Source.Id == targetId && e.Target.Id == sourceId)).ToList();

 foreach (var edge in edges)
 {
 edge.IsBlocked = isBlocked;
 }

 if (edges.Count ==0)
 {
 throw new InvalidOperationException($"No edge found between {sourceId} and {targetId}");
 }
 }

 public List<Node> GetDisasterZones()
 {
 return _nodes.Values.Where(n => n.Type == NodeType.DisasterZone).ToList();
 }

 public List<Node> GetEmergencyStations()
 {
 return _nodes.Values.Where(n => n.Type != NodeType.DisasterZone).ToList();
 }

 public void UpdateZonePriority(string nodeId, int newPriority)
 {
 if (newPriority <1 || newPriority >5)
 throw new ArgumentOutOfRangeException(nameof(newPriority), "Priority must be between1 and5");

 var node = GetNode(nodeId);
 if (node == null)
 throw new InvalidOperationException($"Node {nodeId} not found");

 if (node.Type != NodeType.DisasterZone)
 throw new InvalidOperationException($"Node {nodeId} is not a disaster zone");

 node.Priority = newPriority;
 }

 public NetworkStatistics GetStatistics()
 {
 var blockedRoads = _edges.Count(e => e.IsBlocked);
 var totalCapacity = _edges.Where(e => !e.IsBlocked).Sum(e => e.Capacity);

 return new NetworkStatistics
 {
 TotalNodes = _nodes.Count,
 TotalEdges = _edges.Count /2,
 BlockedRoads = blockedRoads /2,
 TotalNetworkCapacity = totalCapacity /2,
 DisasterZones = GetDisasterZones().Count,
 EmergencyStations = GetEmergencyStations().Count
 };
 }

 public IEnumerable<Node> GetNodesByType(NodeType nodeType)
 {
 return _nodes.Values.Where(n => n.Type == nodeType);
 }
 }

 public class NetworkStatistics
 {
 public int TotalNodes { get; set; }
 public int TotalEdges { get; set; }
 public int BlockedRoads { get; set; }
 public int TotalNetworkCapacity { get; set; }
 public int DisasterZones { get; set; }
 public int EmergencyStations { get; set; }
 }
}