using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using DisasterResponseNetwork.Models;
using DisasterResponseNetwork.Core;
using DisasterResponseNetwork.Algorithms;

namespace DisasterResponseNetwork.Services
{
    
    public class DisasterManager
    {
        private readonly Graph _network;
        private readonly Random _random;

        public Graph Network => _network;

        public DisasterManager()
        {
            _network = new Graph();
            _random = new Random();
        }

       
        public void InitializeAtlantaNetwork()
        {
            Console.WriteLine("Initializing Atlanta Disaster Response Network...");

            
            AddEmergencyStations();

            
            AddDisasterZones();

           
            AddRoadNetwork();

            Console.WriteLine($"Network initialized: {_network.Nodes.Count} nodes, {_network.Edges.Count /2} roads");
        }

        
        private void AddEmergencyStations()
        {
            
            _network.AddNode(new Node("FS1", "Downtown Fire Station", NodeType.FireStation,0,15));
            _network.AddNode(new Node("FS2", "Midtown Fire Station", NodeType.FireStation,0,12));
            _network.AddNode(new Node("FS3", "Buckhead Fire Station", NodeType.FireStation,0,10));

            
            _network.AddNode(new Node("H1", "Grady Hospital", NodeType.Hospital,0,25));
            _network.AddNode(new Node("H2", "Emory Hospital", NodeType.Hospital,0,20));
            _network.AddNode(new Node("H3", "Piedmont Hospital", NodeType.Hospital,0,18));

            
            _network.AddNode(new Node("PS1", "Downtown Police HQ", NodeType.PoliceStation,0,20));
            _network.AddNode(new Node("PS2", "Zone2 Police", NodeType.PoliceStation,0,15));
            _network.AddNode(new Node("PS3", "Buckhead Police", NodeType.PoliceStation,0,12));
        }

        
        private void AddDisasterZones()
        {
            _network.AddNode(new Node("DZ1", "Airport District", NodeType.DisasterZone, _random.Next(1,6)));
            _network.AddNode(new Node("DZ2", "Industrial Zone", NodeType.DisasterZone, _random.Next(1,6)));
            _network.AddNode(new Node("DZ3", "Historic District", NodeType.DisasterZone, _random.Next(1,6)));
            _network.AddNode(new Node("DZ4", "Shopping Center", NodeType.DisasterZone, _random.Next(1,6)));
            _network.AddNode(new Node("DZ5", "Residential Area A", NodeType.DisasterZone, _random.Next(1,6)));
            _network.AddNode(new Node("DZ6", "Residential Area B", NodeType.DisasterZone, _random.Next(1,6)));
        }

        
        private void AddRoadNetwork()
        {
            var connections = new List<(string from, string to, double time, int lanes)>
            {
                
                ("FS1", "H1",5.5,4), ("FS1", "PS1",3.2,4), ("FS1", "DZ3",8.1,3),
                ("FS2", "H2",6.8,3), ("FS2", "PS2",4.5,4), ("FS2", "DZ5",7.2,2),
                ("FS3", "H3",4.3,3), ("FS3", "PS3",3.8,4), ("FS3", "DZ6",9.5,2),
                
               
                ("H1", "PS1",4.7,4), ("H1", "DZ1",12.3,3), ("H1", "DZ2",15.2,2),
                ("H2", "PS2",5.9,3), ("H2", "DZ4",8.7,3), ("H2", "DZ5",6.4,2),
                ("H3", "PS3",3.1,4), ("H3", "DZ6",7.8,3),
                
                
                ("FS1", "FS2",8.9,4), ("FS2", "FS3",11.2,3), ("H1", "H2",9.7,4),
                ("H2", "H3",10.5,3), ("PS1", "PS2",7.3,4), ("PS2", "PS3",13.1,3),
                
                
                ("DZ1", "DZ2",6.8,2), ("DZ2", "DZ3",8.4,3), ("DZ3", "DZ4",5.7,3),
                ("DZ4", "DZ5",7.9,2), ("DZ5", "DZ6",9.2,2), ("DZ1", "DZ4",14.6,2),
                
               
                ("FS1", "DZ1",16.8,2), ("FS2", "DZ2",11.4,3), ("FS3", "DZ3",13.7,2),
                ("PS1", "DZ4",10.2,3), ("PS2", "DZ6",12.8,2), ("H1", "DZ5",18.3,2)
            };

            foreach (var (from, to, time, lanes) in connections)
            {
                var capacity = CalculateCapacity(lanes);
                var edge = new Edge(_network.GetNode(from)!, _network.GetNode(to)!, time, capacity, lanes);
                _network.AddEdge(edge);
            }
        }

        
        private int CalculateCapacity(int lanes)
        {
            return lanes * _random.Next(150,250); //150-250 vehicles per lane per hour
        }

        
        public EmergencyResponseResult FindOptimalResponse(string disasterZoneId)
        {
            var stopwatch = Stopwatch.StartNew();

            var zone = _network.GetNode(disasterZoneId);
            if (zone == null || zone.Type != NodeType.DisasterZone)
                throw new ArgumentException($"Invalid disaster zone ID: {disasterZoneId}");

            var result = new EmergencyResponseResult
            {
                DisasterZoneId = disasterZoneId,
                DisasterZoneName = zone.Name,
                ZonePriority = zone.Priority
            };

           
            result.NearestFireStation = DijkstraAlgorithm.FindNearestStation(_network, disasterZoneId, NodeType.FireStation);
            result.NearestHospital = DijkstraAlgorithm.FindNearestStation(_network, disasterZoneId, NodeType.Hospital);
            result.NearestPoliceStation = DijkstraAlgorithm.FindNearestStation(_network, disasterZoneId, NodeType.PoliceStation);

            stopwatch.Stop();
            result.CalculationTime = stopwatch.ElapsedMilliseconds;

            return result;
        }

        
        public NetworkAnalysisResult PerformNetworkAnalysis()
        {
            var stopwatch = Stopwatch.StartNew();
            var result = new NetworkAnalysisResult();

            Console.WriteLine("\nPerforming comprehensive network analysis...");

           
            var availableResources = new Dictionary<NodeType, int>
            {
                [NodeType.FireStation] =30,
                [NodeType.Hospital] =40,
                [NodeType.PoliceStation] =35
            };

            result.ResourceAllocation = GreedyResourceAllocator.AllocateResources(_network, availableResources, AllocationStrategy.PriorityBased);

            
            var stats = _network.GetStatistics();
            var stations = _network.GetEmergencyStations();
            var zones = _network.GetDisasterZones();

            var totalNetworkCapacity = stats.TotalNetworkCapacity;
            double averageStationToZoneCapacity =0;
            if (stations.Count >0 && zones.Count >0)
            {
                averageStationToZoneCapacity = (double)totalNetworkCapacity / (stations.Count * zones.Count);
            }

            result.CapacityAnalysis = new NetworkCapacityResult
            {
                StationZoneCapacities = new List<StationZoneCapacity>(),
                TotalNetworkCapacity = totalNetworkCapacity,
                AverageStationToZoneCapacity = averageStationToZoneCapacity,
                NetworkEfficiency = totalNetworkCapacity >0 ? averageStationToZoneCapacity / totalNetworkCapacity *100 :0
            };

            
            result.Statistics = stats;

            stopwatch.Stop();
            result.TotalAnalysisTime = stopwatch.ElapsedMilliseconds;

            return result;
        }

       
        public RoadClosureImpact SimulateRoadClosure(string sourceId, string targetId)
        {
            var impact = new RoadClosureImpact
            {
                ClosedRoadSource = sourceId,
                ClosedRoadTarget = targetId
            };

            try
            {
             
                var baselineAnalysis = PerformNetworkAnalysis();

         
                _network.SetRoadStatus(sourceId, targetId, true);
                Console.WriteLine($"Simulating closure of road: {sourceId} <-> {targetId}");

            
                var postClosureAnalysis = PerformNetworkAnalysis();

                impact.ImpactOnResourceAllocation = baselineAnalysis.ResourceAllocation.AverageFulfillment - postClosureAnalysis.ResourceAllocation.AverageFulfillment;
                impact.ImpactOnNetworkCapacity = baselineAnalysis.CapacityAnalysis.AverageStationToZoneCapacity - postClosureAnalysis.CapacityAnalysis.AverageStationToZoneCapacity;
                impact.IsSignificantImpact = Math.Abs(impact.ImpactOnResourceAllocation) >5 || Math.Abs(impact.ImpactOnNetworkCapacity) >10;

               
                _network.SetRoadStatus(sourceId, targetId, false);

                return impact;
            }
            catch (Exception ex)
            {
                impact.ErrorMessage = ex.Message;
                return impact;
            }
        }

       
        public void UpdateZonePriority(string zoneId, int newPriority)
        {
            try
            {
                _network.UpdateZonePriority(zoneId, newPriority);
                Console.WriteLine($"Updated {zoneId} priority to {newPriority}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating zone priority: {ex.Message}");
            }
        }
    }


    public class EmergencyResponseResult
    {
        public string DisasterZoneId { get; set; } = string.Empty;
        public string DisasterZoneName { get; set; } = string.Empty;
        public int ZonePriority { get; set; }
        public DijkstraResult NearestFireStation { get; set; } = null!;
        public DijkstraResult NearestHospital { get; set; } = null!;
        public DijkstraResult NearestPoliceStation { get; set; } = null!;
        public long CalculationTime { get; set; }
    }

    public class NetworkAnalysisResult
    {
        public GreedyAllocationResult ResourceAllocation { get; set; } = null!;
        public NetworkCapacityResult CapacityAnalysis { get; set; } = null!;
        public NetworkStatistics Statistics { get; set; } = null!;
        public long TotalAnalysisTime { get; set; }
    }

    public class RoadClosureImpact
    {
        public string ClosedRoadSource { get; set; } = string.Empty;
        public string ClosedRoadTarget { get; set; } = string.Empty;
        public double ImpactOnResourceAllocation { get; set; }
        public double ImpactOnNetworkCapacity { get; set; }
        public bool IsSignificantImpact { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
    }
}