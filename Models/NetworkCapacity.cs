using System.Collections.Generic;

namespace DisasterResponseNetwork.Models
{
 public class StationZoneCapacity
 {
 public string StationId { get; set; } = string.Empty;
 public string StationName { get; set; } = string.Empty;
 public string ZoneId { get; set; } = string.Empty;
 public string ZoneName { get; set; } = string.Empty;
 public int MaxCapacity { get; set; }
 }

 public class NetworkCapacityResult
 {
 public List<StationZoneCapacity> StationZoneCapacities { get; set; } = new();
 public int TotalNetworkCapacity { get; set; }
 public double AverageStationToZoneCapacity { get; set; }
 public double NetworkEfficiency { get; set; }

 public void PrintSummary()
 {

 System.Console.WriteLine($"Total Network Capacity: {TotalNetworkCapacity}");
 System.Console.WriteLine($"Average Station-to-Zone Capacity: {AverageStationToZoneCapacity:F1}");
 System.Console.WriteLine($"Network Efficiency: {NetworkEfficiency:F1}%");
 }
 }
}
