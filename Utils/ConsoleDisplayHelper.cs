using System;
using System.Collections.Generic;
using System.Linq;
using DisasterResponseNetwork.Models;
using DisasterResponseNetwork.Core;
using DisasterResponseNetwork.Algorithms;
using DisasterResponseNetwork.Services;

namespace DisasterResponseNetwork.Utils
{
 public static class ConsoleDisplayHelper
 {
 public static void DisplayNetworkOverview(Graph network)
 {
 Console.WriteLine("\n" + "=".PadRight(80, '='));
 Console.WriteLine("DISASTER RESPONSE NETWORK OVERVIEW".PadLeft(57));
 Console.WriteLine("=".PadRight(80, '='));

 var stats = network.GetStatistics();

 Console.WriteLine($"│ Total Nodes: {stats.TotalNodes,-15} │ Total Roads: {stats.TotalEdges,-15} │");
 Console.WriteLine($"│ Emergency Stations: {stats.EmergencyStations,-8} │ Disaster Zones: {stats.DisasterZones,-10} │");
 Console.WriteLine($"│ Blocked Roads: {stats.BlockedRoads,-12} │ Network Capacity: {stats.TotalNetworkCapacity,-8} │");
 Console.WriteLine("─".PadRight(80, '─'));

 DisplayNodesByType(network);
 }

 private static void DisplayNodesByType(Graph network)
 {
 var nodesByType = network.Nodes.GroupBy(n => n.Type).ToList();

 foreach (var group in nodesByType)
 {
 Console.WriteLine($"\n{group.Key}s:");
 Console.WriteLine("┌─────────────────────────────────────────────────────────────────┐");
 Console.WriteLine("│ ID │ Name │ Priority │ Resources │");
 Console.WriteLine("├─────────────────────────────────────────────────────────────────┤");

 foreach (var node in group.OrderBy(n => n.Id))
 {
 var priority = node.Type == NodeType.DisasterZone ? node.Priority.ToString() : "N/A";
 var resources = node.Type != NodeType.DisasterZone ? node.ResourceCapacity.ToString() : "N/A";

 Console.WriteLine($"│ {node.Id,-4} │ {node.Name,-23} │ {priority,-8} │ {resources,-9} │");
 }
 Console.WriteLine("└─────────────────────────────────────────────────────────────────┘");
 }
 }

 public static void DisplayShortestPaths(Graph network, Dictionary<string, DijkstraResult> results, string sourceId)
 {
 var sourceName = network.GetNode(sourceId)?.Name ?? sourceId;

 Console.WriteLine("\n" + "=".PadRight(100, '='));
 Console.WriteLine($"SHORTEST PATHS FROM {sourceName.ToUpper()}".PadLeft(60));
 Console.WriteLine("=".PadRight(100, '='));

 Console.WriteLine("┌──────────────────────────────────────────────────────────────────────────────────────────────┐");
 Console.WriteLine("│ Destination │ Distance (min) │ Path (Node IDs) │");
 Console.WriteLine("├──────────────────────────────────────────────────────────────────────────────────────────────┤");

 foreach (var (targetId, result) in results.OrderBy(r => r.Value.TotalDistance))
 {
 var targetName = network.GetNode(targetId)?.Name ?? targetId;
 var distance = result.IsPathFound ? result.TotalDistance.ToString("F1") : "No Path";
 var pathIds = result.GetPathIdsString();

 if (pathIds.Length >40)
 pathIds = pathIds.Substring(0,37) + "...";

 Console.WriteLine($"│ {targetName,-26} │ {distance,-14} │ {pathIds,-41} │");
 }

 Console.WriteLine("└──────────────────────────────────────────────────────────────────────────────────────────────┘");
 }

 public static void DisplayResourceAllocation(GreedyAllocationResult allocation)
 {
 Console.WriteLine("\n" + "=".PadRight(120, '='));
 Console.WriteLine($"RESOURCE ALLOCATION RESULTS ({allocation.Strategy})".PadLeft(75));
 Console.WriteLine("=".PadRight(120, '='));

 Console.WriteLine("┌────────────────────────────────────────────────────────────────────────────────────────────────────────────────┐");
 Console.WriteLine("│ Zone │ Priority │ Fire │ Medical │ Police │ Total │ Fulfillment │");
 Console.WriteLine("├────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤");

 foreach (var zone in allocation.Allocations.OrderByDescending(a => a.Priority))
 {
 var fire = zone.AllocatedResources.GetValueOrDefault(NodeType.FireStation,0);
 var medical = zone.AllocatedResources.GetValueOrDefault(NodeType.Hospital,0);
 var police = zone.AllocatedResources.GetValueOrDefault(NodeType.PoliceStation,0);
 var total = zone.TotalAllocatedResources;
 var fulfillment = zone.FulfillmentPercentage;

 Console.WriteLine($"│ {zone.ZoneName,-24} │ {zone.Priority,-8} │ {fire,-4} │ {medical,-7} │ {police,-6} │ {total,-5} │ {fulfillment,-9:F1}% │");
 }

 Console.WriteLine("└────────────────────────────────────────────────────────────────────────────────────────────────────────────────┘");

 Console.WriteLine($"\nSummary:");
 Console.WriteLine($" Total Zones Served: {allocation.TotalZonesServed}");
 Console.WriteLine($" Average Fulfillment: {allocation.AverageFulfillment:F1}%");

 Console.WriteLine($"\nRemaining Resources:");
 foreach (var (type, count) in allocation.RemainingResources.Where(r => r.Value >0))
 {
 Console.WriteLine($" {type}: {count}");
 }
 }

 public static void DisplayMaxFlowResult(Graph network, object flowResult)
 {
 Console.WriteLine("Max flow analysis removed from this build.");
 }

 public static void DisplayNetworkCapacityAnalysis(NetworkCapacityResult capacity)
 {
 Console.WriteLine("\n" + "=".PadRight(100, '='));
 Console.WriteLine("NETWORK CAPACITY ANALYSIS".PadLeft(62));
 Console.WriteLine("=".PadRight(100, '='));

 Console.WriteLine($"Total Network Capacity: {capacity.TotalNetworkCapacity} units");
 Console.WriteLine($"Average Station-to-Zone Capacity: {capacity.AverageStationToZoneCapacity:F1} units");
 Console.WriteLine($"Network Efficiency: {capacity.NetworkEfficiency:F1}%");

 var topCapacities = capacity.StationZoneCapacities
 .OrderByDescending(c => c.MaxCapacity)
 .Take(10)
 .ToList();

 if (topCapacities.Any())
 {
 Console.WriteLine("\nTop10 Station-to-Zone Capacities:");
 Console.WriteLine("┌────────────────────────────────────────────────────────────────────────────────┐");
 Console.WriteLine("│ Station │ Zone │ Capacity │");
 Console.WriteLine("├────────────────────────────────────────────────────────────────────────────────┤");

 foreach (var capacity_item in topCapacities)
 {
 Console.WriteLine($"│ {capacity_item.StationName,-24} │ {capacity_item.ZoneName,-24} │ {capacity_item.MaxCapacity,-8} │");
 }
 Console.WriteLine("└────────────────────────────────────────────────────────────────────────────────┘");
 }
 }

 public static void DisplayPerformanceMetrics(Dictionary<string, long> executionTimes)
 {
 Console.WriteLine("\n" + "=".PadRight(80, '='));
 Console.WriteLine("ALGORITHM PERFORMANCE METRICS".PadLeft(55));
 Console.WriteLine("=".PadRight(80, '='));

 Console.WriteLine("┌─────────────────────────────────────────────────────────────────────────┐");
 Console.WriteLine("│ Algorithm │ Time (ms) │ Complexity │");
 Console.WriteLine("├─────────────────────────────────────────────────────────────────────────┤");

 var algorithms = new Dictionary<string, string>
 {
 ["Dijkstra"] = "O((V+E)logV)",
 ["Greedy Allocation"] = "O(N log N)",
 ["Edmonds-Karp"] = "O(V*E²)",
 ["Network Analysis"] = "Combined"
 };

 foreach (var (algorithm, complexity) in algorithms)
 {
 var time = executionTimes.GetValueOrDefault(algorithm,0);
 Console.WriteLine($"│ {algorithm,-28} │ {time,-9} │ {complexity,-14} │");
 }

 Console.WriteLine("└─────────────────────────────────────────────────────────────────────────┘");
 }

 public static void DisplayRoadClosureImpact(RoadClosureImpact impact, Graph network)
 {
 Console.WriteLine("\n" + "=".PadRight(80, '='));
 Console.WriteLine("ROAD CLOSURE IMPACT ANALYSIS".PadLeft(54));
 Console.WriteLine("=".PadRight(80, '='));

 var sourceName = network.GetNode(impact.ClosedRoadSource)?.Name ?? impact.ClosedRoadSource;
 var targetName = network.GetNode(impact.ClosedRoadTarget)?.Name ?? impact.ClosedRoadTarget;

 Console.WriteLine($"Closed Road: {sourceName} ↔ {targetName}");
 Console.WriteLine($"Impact on Resource Allocation: {impact.ImpactOnResourceAllocation:+0.0;-0.0;0.0}%");
 Console.WriteLine($"Impact on Network Capacity: {impact.ImpactOnNetworkCapacity:+0.0;-0.0;0.0} units");
 Console.WriteLine($"Significant Impact: {(impact.IsSignificantImpact ? "YES" : "NO")}");

 if (!string.IsNullOrEmpty(impact.ErrorMessage))
 {
 Console.WriteLine($"Error: {impact.ErrorMessage}");
 }
 }

 public static void DisplayMenu()
 {
 Console.WriteLine("\n" + "=".PadRight(60, '='));
 Console.WriteLine("DISASTER RESPONSE NETWORK - INTERACTIVE MENU".PadLeft(52));
 Console.WriteLine("=".PadRight(60, '='));
 Console.WriteLine("1. View Network Overview");
 Console.WriteLine("2. Find Shortest Paths (Dijkstra)");
 Console.WriteLine("3. Perform Resource Allocation (Greedy)");
 Console.WriteLine("4. Analyze Network Capacity (Max Flow)");
 Console.WriteLine("5. Complete Network Analysis");
 Console.WriteLine("6. Simulate Road Closure");
 Console.WriteLine("7. Update Zone Priority");
 Console.WriteLine("8. View Performance Metrics");
 Console.WriteLine("9. Exit");
 Console.WriteLine("10. Edge Calculation");
 Console.WriteLine("─".PadRight(60, '─'));
 Console.Write("Select option (1-10): ");
 }

 public static void DisplayEdges(Graph network)
 {
 Console.WriteLine("\n" + "=".PadRight(80, '='));
 Console.WriteLine("EDGE CALCULATION".PadLeft(52));
 Console.WriteLine("=".PadRight(80, '='));

 Console.WriteLine("┌──────────────────────────────────────────────────────────────────────────────────────┐");
 Console.WriteLine("│ Source │ Target │ Response Time (min) │ Road Capacity │");
 Console.WriteLine("├──────────────────────────────────────────────────────────────────────────────────────┤");

 var seen = new HashSet<string>();

 foreach (var edge in network.Edges)
 {
 var src = edge.Source.Id;
 var tgt = edge.Target.Id;
 var key = string.Compare(src, tgt, StringComparison.Ordinal) <0 ? $"{src}|{tgt}" : $"{tgt}|{src}";

 if (seen.Contains(key))
 continue;

 seen.Add(key);

 var responseTime = edge.Weight.ToString("F1");
 var capacity = edge.Capacity;

 Console.WriteLine($"│ {src,-6} │ {tgt,-6} │ {responseTime,-19} │ {capacity,-13} │");
 }

 Console.WriteLine("└──────────────────────────────────────────────────────────────────────────────────────┘");
 }
 }
}