using System;
using System.Collections.Generic;
using System.Diagnostics;
using DisasterResponseNetwork.Services;
using DisasterResponseNetwork.Utils;
using DisasterResponseNetwork.Algorithms;
using DisasterResponseNetwork.Models;

namespace DisasterResponseNetwork
{
    /// <summary>
    /// Main program class for the Dynamic Disaster Response Network Optimization system
    /// 
    /// This program implements a comprehensive disaster response network simulation using:
    /// - Dijkstra's Algorithm for shortest path finding (Time: O((V+E)logV))
    /// - Greedy Algorithm for resource allocation (Time: O(N log N))
    /// 
    /// The system simulates a portion of Atlanta's emergency response infrastructure
    /// with dynamic road closures and priority updates.
    /// </summary>
    class Program
    {
        private static DisasterManager? _disasterManager;
        private static Dictionary<string, long> _performanceMetrics = new();

        /// <summary>
        /// Main entry point of the application
        /// Initializes the network and provides an interactive console interface
        /// </summary>
        static void Main(string[] args)
        {
            try
            {
                Console.Clear();
                DisplayWelcomeBanner();
                
                // Initialize the disaster response network
                InitializeSystem();
                
                // Start interactive menu
                RunInteractiveMode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Critical Error: {ex.Message}");
                Console.WriteLine("Press any key to exit...");
                Console.ReadKey();
            }
        }

        /// <summary>
        /// Displays the welcome banner and system information
        /// </summary>
        private static void DisplayWelcomeBanner()
        {
            Console.WriteLine("╔══════════════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                  DYNAMIC DISASTER RESPONSE NETWORK OPTIMIZATION              ║");
            Console.WriteLine("║                              Graph Algorithms Project                        ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════════════════════╝");
            Console.WriteLine();
        }

        /// <summary>
        /// Initializes the disaster response management system
        /// </summary>
        private static void InitializeSystem()
        {
            Console.WriteLine("Initializing Disaster Response Network System...\n");
            
            var stopwatch = Stopwatch.StartNew();
            _disasterManager = new DisasterManager();
            _disasterManager.InitializeAtlantaNetwork();
            stopwatch.Stop();

            _performanceMetrics["System Initialization"] = stopwatch.ElapsedMilliseconds;
            
            Console.WriteLine($"System initialized successfully in {stopwatch.ElapsedMilliseconds}ms\n");
            
            // Display initial network overview
            ConsoleDisplayHelper.DisplayNetworkOverview(_disasterManager.Network);
        }

        /// <summary>
        /// Runs the interactive console interface
        /// </summary>
        private static void RunInteractiveMode()
        {
            bool running = true;
            
            while (running)
            {
                try
                {
                    ConsoleDisplayHelper.DisplayMenu();
                    var input = Console.ReadLine();
                    
                    if (int.TryParse(input, out int choice))
                    {
                        running = ProcessMenuChoice(choice);
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Please enter a number between 1 and 9.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                }
            }
        }

        /// <summary>
        /// Processes user menu selections
        /// </summary>
        private static bool ProcessMenuChoice(int choice)
        {
            switch (choice)
            {
                case 1:
                    ViewNetworkOverview();
                    break;
                case 2:
                    FindShortestPaths();
                    break;
                case 3:
                    PerformResourceAllocation();
                    break;
                case 4:
                    AnalyzeNetworkCapacity();
                    break;
                case 5:
                    PerformCompleteAnalysis();
                    break;
                case 6:
                    SimulateRoadClosure();
                    break;
                case 7:
                    UpdateZonePriority();
                    break;
                case 8:
                    ViewPerformanceMetrics();
                    break;
                case 9:
                    Console.WriteLine("Thank you for using the Disaster Response Network System!");
                    return false;
                case 10:
                    ViewEdgesAndWeights();
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please select a number between 1 and 9.");
                    break;
            }
            
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            return true;
        }

        /// <summary>
        /// Menu Option 1: Display network overview
        /// </summary>
        private static void ViewNetworkOverview()
        {
            Console.Clear();
            ConsoleDisplayHelper.DisplayNetworkOverview(_disasterManager!.Network);
        }

        /// <summary>
        /// Menu Option 2: Find shortest paths using Dijkstra's algorithm
        /// </summary>
        private static void FindShortestPaths()
        {
            Console.Clear();
            Console.WriteLine("=== SHORTEST PATH ANALYSIS (DIJKSTRA'S ALGORITHM) ===");
            Console.WriteLine("Time Complexity: O((V + E) log V)");
            Console.WriteLine("Space Complexity: O(V)\n");

            // List available nodes
            Console.WriteLine("Available nodes:");
            foreach (var node in _disasterManager!.Network.Nodes.OrderBy(n => n.Id))
            {
                Console.WriteLine($"  {node.Id}: {node.Name} ({node.Type})");
            }

            Console.Write("\nEnter source node ID: ");
            var sourceId = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(sourceId) || _disasterManager.Network.GetNode(sourceId) == null)
            {
                Console.WriteLine("Invalid source node ID.");
                return;
            }

            var stopwatch = Stopwatch.StartNew();
            var results = DijkstraAlgorithm.FindAllShortestPaths(_disasterManager.Network, sourceId);
            stopwatch.Stop();

            _performanceMetrics["Dijkstra"] = stopwatch.ElapsedMilliseconds;

            Console.Clear();
            ConsoleDisplayHelper.DisplayShortestPaths(_disasterManager.Network, results, sourceId);
            Console.WriteLine($"\nExecution Time: {stopwatch.ElapsedMilliseconds}ms");
        }

        /// <summary>
        /// Menu Option 3: Perform resource allocation using greedy algorithm
        /// </summary>
        private static void PerformResourceAllocation()
        {
            Console.Clear();
            Console.WriteLine("=== RESOURCE ALLOCATION (GREEDY ALGORITHM) ===");
            Console.WriteLine("Time Complexity: O(N log N)");
            Console.WriteLine("Space Complexity: O(N)\n");

            // Define available resources
            var availableResources = new Dictionary<NodeType, int>
            {
                [NodeType.FireStation] = 30,
                [NodeType.Hospital] = 40,
                [NodeType.PoliceStation] = 35
            };

            Console.WriteLine("Available Resources:");
            foreach (var (type, count) in availableResources)
            {
                Console.WriteLine($"  {type}: {count} units");
            }

            Console.WriteLine("\nAllocation Strategy:");
            Console.WriteLine("Only Priority-Based (zones with higher priority get resources first)");
            
            var stopwatch = Stopwatch.StartNew();
            var result = GreedyResourceAllocator.AllocateResources(_disasterManager!.Network, availableResources, AllocationStrategy.PriorityBased);
            stopwatch.Stop();

            _performanceMetrics["Greedy Allocation"] = stopwatch.ElapsedMilliseconds;

            Console.Clear();
            ConsoleDisplayHelper.DisplayResourceAllocation(result);
            Console.WriteLine($"\nExecution Time: {stopwatch.ElapsedMilliseconds}ms");
        }

        /// <summary>
        /// Menu Option 4: Analyze network capacity
        /// </summary>
        private static void AnalyzeNetworkCapacity()
        {
            Console.Clear();
            Console.WriteLine("=== NETWORK CAPACITY ANALYSIS ===");
            Console.WriteLine("(Simplified capacity summary)");
            Console.WriteLine("\nAvailable nodes:");
            foreach (var node in _disasterManager!.Network.Nodes.OrderBy(n => n.Id))
            {
                Console.WriteLine($"  {node.Id}: {node.Name} ({node.Type})");
            }

            Console.WriteLine();
            var stopwatch = Stopwatch.StartNew();
            var analysis = _disasterManager!.PerformNetworkAnalysis();
            stopwatch.Stop();

            _performanceMetrics["Network Analysis"] = stopwatch.ElapsedMilliseconds;

            Console.Clear();
            ConsoleDisplayHelper.DisplayNetworkCapacityAnalysis(analysis.CapacityAnalysis);
            Console.WriteLine($"\nExecution Time: {stopwatch.ElapsedMilliseconds}ms");
        }

        /// <summary>
        /// Menu Option 5: Perform complete network analysis
        /// </summary>
        private static void PerformCompleteAnalysis()
        {
            Console.Clear();
            Console.WriteLine("=== COMPREHENSIVE NETWORK ANALYSIS ===");
            Console.WriteLine("Running all algorithms for complete system evaluation...\n");

            var stopwatch = Stopwatch.StartNew();
            var analysis = _disasterManager!.PerformNetworkAnalysis();
            stopwatch.Stop();

            _performanceMetrics["Network Analysis"] = stopwatch.ElapsedMilliseconds;

            // Display resource allocation
            ConsoleDisplayHelper.DisplayResourceAllocation(analysis.ResourceAllocation);

            // Display capacity analysis
            ConsoleDisplayHelper.DisplayNetworkCapacityAnalysis(analysis.CapacityAnalysis);

            Console.WriteLine($"\nTotal Analysis Time: {stopwatch.ElapsedMilliseconds}ms");
        }

        /// <summary>
        /// Menu Option 6: Simulate road closure and analyze impact
        /// </summary>
        private static void SimulateRoadClosure()
        {
            Console.Clear();
            Console.WriteLine("=== ROAD CLOSURE SIMULATION ===");
            Console.WriteLine("Analyze the impact of blocking a road on network performance\n");

            // Show available roads
            Console.WriteLine("Available roads (showing first 10):");
            var roads = _disasterManager!.Network.Edges.Take(10).ToList();
            for (int i = 0; i < roads.Count; i++)
            {
                var road = roads[i];
                Console.WriteLine($"  {i + 1}. {road.Source.Name} ↔ {road.Target.Name}");
            }

            Console.Write($"\nSelect road to close (1-{roads.Count}): ");
            if (int.TryParse(Console.ReadLine(), out int choice) && choice >= 1 && choice <= roads.Count)
            {
                var selectedRoad = roads[choice - 1];
                
                var stopwatch = Stopwatch.StartNew();
                var impact = _disasterManager.SimulateRoadClosure(selectedRoad.Source.Id, selectedRoad.Target.Id);
                stopwatch.Stop();

                Console.Clear();
                ConsoleDisplayHelper.DisplayRoadClosureImpact(impact, _disasterManager.Network);
                Console.WriteLine($"\nAnalysis Time: {stopwatch.ElapsedMilliseconds}ms");
            }
            else
            {
                Console.WriteLine("Invalid selection.");
            }
        }

        /// <summary>
        /// Menu Option 7: Update disaster zone priority
        /// </summary>
        private static void UpdateZonePriority()
        {
            Console.Clear();
            Console.WriteLine("=== UPDATE ZONE PRIORITY ===");
            Console.WriteLine("Dynamically change disaster zone priorities\n");

            // Show disaster zones
            var zones = _disasterManager!.Network.GetDisasterZones();
            Console.WriteLine("Disaster Zones:");
            foreach (var zone in zones)
            {
                Console.WriteLine($"  {zone.Id}: {zone.Name} (Priority: {zone.Priority})");
            }

            Console.Write("\nEnter zone ID to update: ");
            var zoneId = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(zoneId) || !zones.Any(z => z.Id == zoneId))
            {
                Console.WriteLine("Invalid zone ID.");
                return;
            }

            Console.Write("Enter new priority (1-5): ");
            if (int.TryParse(Console.ReadLine(), out int priority) && priority >= 1 && priority <= 5)
            {
                _disasterManager.UpdateZonePriority(zoneId, priority);
                Console.WriteLine($"Priority updated successfully for {zoneId}");
                
                // Show updated resource allocation
                var availableResources = new Dictionary<NodeType, int>
                {
                    [NodeType.FireStation] = 30,
                    [NodeType.Hospital] = 40,
                    [NodeType.PoliceStation] = 35
                };

                var newAllocation = GreedyResourceAllocator.AllocateResources(
                    _disasterManager.Network, availableResources, AllocationStrategy.PriorityBased);
                
                Console.WriteLine("\nUpdated Resource Allocation:");
                ConsoleDisplayHelper.DisplayResourceAllocation(newAllocation);
            }
            else
            {
                Console.WriteLine("Invalid priority. Must be between 1 and 5.");
            }
        }

        /// <summary>
        /// Menu Option 8: View algorithm performance metrics
        /// </summary>
        private static void ViewPerformanceMetrics()
        {
            Console.Clear();
            ConsoleDisplayHelper.DisplayPerformanceMetrics(_performanceMetrics);
        }

        /// <summary>
        /// New Menu Option: View all edges and their weights
        /// </summary>
        private static void ViewEdgesAndWeights()
        {
            Console.Clear();
            Console.WriteLine("=== NETWORK EDGES AND WEIGHTS ===\n");
            ConsoleDisplayHelper.DisplayEdges(_disasterManager!.Network);
        }
    }
}