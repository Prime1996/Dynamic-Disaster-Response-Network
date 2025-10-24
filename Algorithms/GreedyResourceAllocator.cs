using System;
using System.Collections.Generic;
using System.Linq;
using DisasterResponseNetwork.Models;
using DisasterResponseNetwork.Core;

namespace DisasterResponseNetwork.Algorithms
{
 public class GreedyResourceAllocator
 {
 public static GreedyAllocationResult AllocateResources(
 Graph graph,
 Dictionary<NodeType, int> availableResources,
 AllocationStrategy strategy = AllocationStrategy.PriorityBased)
 {
 if (graph == null)
 throw new ArgumentNullException(nameof(graph));
 if (availableResources == null)
 throw new ArgumentNullException(nameof(availableResources));

 var disasterZones = graph.GetDisasterZones();
 var allocations = new List<ResourceAllocation>();
 var remainingResources = new Dictionary<NodeType, int>(availableResources);

 var prioritizedZones = GetPriorityBasedOrder(disasterZones);

 foreach (var zone in prioritizedZones)
 {
 var allocation = new ResourceAllocation
 {
 ZoneId = zone.Id,
 ZoneName = zone.Name,
 Priority = zone.Priority,
 AllocatedResources = new Dictionary<NodeType, int>()
 };

 var requiredResources = CalculateRequiredResources(zone);

 foreach (var (resourceType, required) in requiredResources)
 {
 var available = remainingResources.GetValueOrDefault(resourceType,0);
 var allocated = Math.Min(required, available);
 if (allocated >0)
 {
 allocation.AllocatedResources[resourceType] = allocated;
 remainingResources[resourceType] -= allocated;
 }
 }

 var totalRequired = requiredResources.Values.Sum();
 var totalAllocated = allocation.AllocatedResources.Values.Sum();
 allocation.FulfillmentPercentage = totalRequired >0 ? (double)totalAllocated / totalRequired *100 :100;

 allocations.Add(allocation);
 }

 return new GreedyAllocationResult
 {
 Allocations = allocations,
 RemainingResources = remainingResources,
 TotalZonesServed = allocations.Count(a => a.AllocatedResources.Any()),
 AverageFulfillment = allocations.Any() ? allocations.Average(a => a.FulfillmentPercentage) :0,
 Strategy = AllocationStrategy.PriorityBased
 };
 }

 private static List<Node> GetPriorityBasedOrder(List<Node> disasterZones)
 {
 return disasterZones.OrderByDescending(z => z.Priority).ToList();
 }

 private static Dictionary<NodeType, int> CalculateRequiredResources(Node zone)
 {
 var baseRequirement = zone.Priority *2;

 return new Dictionary<NodeType, int>
 {
 [NodeType.FireStation] = baseRequirement + (zone.Priority >=4 ?2 :0),
 [NodeType.Hospital] = baseRequirement + (zone.Priority >=3 ?1 :0),
 [NodeType.PoliceStation] = baseRequirement
 };
 }

 public static GreedyAllocationResult ReallocateResources(
 Graph graph,
 Dictionary<NodeType, int> totalResources,
 AllocationStrategy strategy = AllocationStrategy.PriorityBased)
 {
 return AllocateResources(graph, totalResources, strategy);
 }
 }

 public enum AllocationStrategy
 {
 PriorityBased
 }

 public class ResourceAllocation
 {
 public string ZoneId { get; set; } = string.Empty;
 public string ZoneName { get; set; } = string.Empty;
 public int Priority { get; set; }
 public Dictionary<NodeType, int> AllocatedResources { get; set; } = new();
 public double FulfillmentPercentage { get; set; }

 public int TotalAllocatedResources => AllocatedResources.Values.Sum();
 }

 public class GreedyAllocationResult
 {
 public List<ResourceAllocation> Allocations { get; set; } = new();
 public Dictionary<NodeType, int> RemainingResources { get; set; } = new();
 public int TotalZonesServed { get; set; }
 public double AverageFulfillment { get; set; }
 public AllocationStrategy Strategy { get; set; }

 public void PrintSummary()
 {
 Console.WriteLine($"\n=== Resource Allocation Summary ({Strategy}) ===");
 Console.WriteLine($"Total Zones Served: {TotalZonesServed}");
 Console.WriteLine($"Average Fulfillment: {AverageFulfillment:F1}%");

 Console.WriteLine("\nRemaining Resources:");
 foreach (var (type, count) in RemainingResources.Where(r => r.Value >0))
 {
 Console.WriteLine($" {type}: {count}");
 }
 }
 }
}