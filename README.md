# Dynamic Disaster Response Network Optimization

A comprehensive C# console application implementing graph algorithms for optimizing emergency response networks during disasters. This academic project simulates a portion of Atlanta's emergency infrastructure using advanced algorithms for route optimization, resource allocation, and network flow analysis.

## 🎯 Project Overview

This system simulates a disaster response network where:
- **Nodes** represent emergency stations (fire, hospital, police) and disaster zones
- **Edges** represent roads with travel times and traffic capacities
- **Dynamic updates** handle road closures and changing priorities in real-time

## 🧠 Algorithms Implemented

### 1. Dijkstra's Algorithm
- **Purpose**: Find shortest paths between emergency stations and disaster zones
- **Time Complexity**: O((V + E) log V)
- **Use Case**: Route optimization for emergency vehicles

### 2. Greedy Resource Allocation
- **Purpose**: Efficiently allocate emergency resources to high-priority zones
- **Time Complexity**: O(N log N)
- **Strategies**: Priority-based, Proximity-based, and Hybrid approaches

### 3. Edmonds-Karp Maximum Flow
- **Purpose**: Calculate maximum traffic flow through the network
- **Time Complexity**: O(V × E²)
- **Use Case**: Network capacity analysis and bottleneck identification

## 🏗️ System Architecture

```
DisasterResponseNetwork/
├── Models/
│   ├── Node.cs              # Network nodes (stations/zones)
│   └── Edge.cs              # Network edges (roads)
├── Core/
│   └── Graph.cs             # Graph data structure and operations
├── Algorithms/
│   ├── DijkstraAlgorithm.cs # Shortest path implementation
│   ├── GreedyResourceAllocator.cs # Resource allocation logic
│   └── EdmondsKarpMaxFlow.cs # Maximum flow algorithm
├── Services/
│   └── DisasterManager.cs   # Central coordination service
├── Utils/
│   └── ConsoleDisplayHelper.cs # Output formatting utilities
└── Program.cs               # Main application entry point
```

## 📋 Features

### Core Functionality
- ✅ **Network Initialization**: Creates Atlanta-based emergency network with 15 nodes
- ✅ **Shortest Path Finding**: Dijkstra's algorithm for route optimization  
- ✅ **Resource Allocation**: Greedy algorithm with multiple strategies
- ✅ **Flow Analysis**: Edmonds-Karp for network capacity evaluation
- ✅ **Dynamic Updates**: Real-time road closures and priority changes
- ✅ **Performance Metrics**: Execution time measurement using Stopwatch

### Interactive Features
- 🎮 **Interactive Console Menu**: User-friendly navigation
- 📊 **Formatted Table Output**: Clean, readable results display
- 🚧 **Road Closure Simulation**: Impact analysis of blocked routes
- 🎯 **Priority Management**: Dynamic disaster zone priority updates
- 📈 **Comprehensive Analysis**: Combined algorithm execution

## 🚀 Getting Started

### Prerequisites
- .NET 8.0 or later
- Visual Studio 2022 or VS Code
- Windows/Linux/macOS

### Installation & Setup

1. **Clone or Download** the project to your local machine
2. **Open Terminal/Command Prompt** and navigate to project directory:
   ```bash
   cd C:\DisasterResponseNetwork
   ```

3. **Restore Dependencies** (if needed):
   ```bash
   dotnet restore
   ```

4. **Build the Project**:
   ```bash
   dotnet build
   ```

5. **Run the Application**:
   ```bash
   dotnet run
   ```

### Alternative: Visual Studio
1. Open `DisasterResponseNetwork.sln` in Visual Studio
2. Set `DisasterResponseNetwork` as startup project
3. Press F5 or click "Start Debugging"

## 💻 Usage Guide

### Main Menu Options

1. **View Network Overview**
   - Displays complete network topology
   - Shows all nodes, edges, and current status
   - Network statistics and capacity information

2. **Find Shortest Paths (Dijkstra)**
   - Select source node from available options
   - Calculates shortest paths to all other nodes
   - Displays travel times and route information

3. **Perform Resource Allocation (Greedy)**
   - Choose allocation strategy (Priority/Proximity/Hybrid)
   - Automatically allocates resources to disaster zones
   - Shows fulfillment percentages and remaining resources

4. **Analyze Network Capacity (Max Flow)**
   - Select source and sink nodes
   - Calculates maximum flow capacity
   - Displays flow paths and bottlenecks

5. **Complete Network Analysis**
   - Runs all algorithms in sequence
   - Provides comprehensive system evaluation
   - Combined performance metrics

6. **Simulate Road Closure**
   - Select road to block from list
   - Analyzes impact on network performance
   - Shows before/after comparison

7. **Update Zone Priority**
   - Modify disaster zone priorities (1-5 scale)
   - Automatically recalculates resource allocation
   - Shows updated assignments

8. **View Performance Metrics**
   - Displays execution times for all algorithms
   - Algorithm complexity information
   - System performance analysis

## 📊 Sample Output

### Network Overview
```
===============================================================================
                    DISASTER RESPONSE NETWORK OVERVIEW
===============================================================================
│ Total Nodes: 15             │ Total Roads: 26             │
│ Emergency Stations: 9       │ Disaster Zones: 6           │
│ Blocked Roads: 0            │ Network Capacity: 12450     │
```

### Shortest Path Results
```
┌──────────────────────────────────────────────────────────────────────────────────────────────┐
│ Destination                │ Distance (min) │ Path                                      │
├──────────────────────────────────────────────────────────────────────────────────────────────┤
│ Grady Hospital             │ 5.5            │ Downtown Fire Station -> Grady Hospital  │
│ Downtown Police HQ         │ 3.2            │ Downtown Fire Station -> Downtown Poli.. │
```

### Resource Allocation
```
┌────────────────────────────────────────────────────────────────────────────────────────────────────────────────┐
│ Zone                     │ Priority │ Fire │ Medical │ Police │ Total │ Fulfillment │
├────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ Industrial Zone          │ 5        │ 6    │ 8       │ 5      │ 19    │ 90.5%       │
│ Airport District         │ 4        │ 4    │ 6       │ 4      │ 14    │ 82.4%       │
```

## 🎮 Network Configuration

### Atlanta-Inspired Network Topology

**Emergency Stations:**
- 3 Fire Stations (Downtown, Midtown, Buckhead)
- 3 Hospitals (Grady, Emory, Piedmont)  
- 3 Police Stations (Downtown HQ, Zone 2, Buckhead)

**Disaster Zones:**
- Airport District, Industrial Zone, Historic District
- Shopping Center, Residential Areas A & B
- Randomly assigned priorities (1-5 scale)

**Road Network:**
- 26 bidirectional roads connecting all nodes
- Travel times: 3-18 minutes based on Atlanta geography
- Capacities: 300-1000 vehicles/hour based on lanes
- Dynamic blocking capability for simulation

## 🔧 Technical Implementation

### Object-Oriented Design
- **Separation of Concerns**: Clear separation between data models, algorithms, and presentation
- **SOLID Principles**: Single responsibility, open/closed, dependency inversion
- **Error Handling**: Comprehensive exception handling and input validation
- **Performance Monitoring**: Built-in execution time measurement

### Algorithm Optimizations
- **Dijkstra**: Priority queue implementation for optimal performance
- **Greedy**: Multiple allocation strategies for different scenarios
- **Max Flow**: Efficient residual graph construction and BFS pathfinding

### Data Structures
- **Adjacency List**: Efficient graph representation
- **Priority Queue**: Sorted set for Dijkstra's algorithm
- **Hash Maps**: Fast node and edge lookups
- **Result Objects**: Structured data return patterns

## 📈 Performance Analysis

### Algorithm Complexities
| Algorithm | Time Complexity | Space Complexity | Use Case |
|-----------|-----------------|------------------|----------|
| Dijkstra | O((V+E) log V) | O(V) | Shortest paths |
| Greedy | O(N log N) | O(N) | Resource allocation |
| Edmonds-Karp | O(V × E²) | O(V²) | Maximum flow |

### Typical Execution Times (15-node network)
- Dijkstra: 1-5 ms
- Greedy Allocation: 1-3 ms  
- Edmonds-Karp: 5-15 ms
- Complete Analysis: 10-25 ms

## 🧪 Testing & Validation

### Test Scenarios
1. **Normal Operation**: All roads open, standard priorities
2. **Road Closures**: Single and multiple road blockages
3. **Priority Changes**: Dynamic zone priority updates
4. **Edge Cases**: Disconnected components, zero capacities
5. **Performance**: Large network stress testing

### Validation Methods
- **Path Verification**: Manual route checking against expected results
- **Flow Conservation**: Ensuring flow in equals flow out
- **Resource Constraints**: Validating allocation doesn't exceed availability
- **Network Integrity**: Confirming graph consistency after updates

## 🔮 Future Enhancements

### Potential Improvements
- **GUI Implementation**: Windows Forms or WPF interface
- **Real-time Visualization**: Dynamic network graphs
- **Database Integration**: Persistent network configurations
- **Machine Learning**: Predictive resource allocation
- **Web API**: REST services for external integration
- **Mobile App**: Field response team interface

### Algorithm Extensions
- **A* Search**: Heuristic-based pathfinding
- **Multi-criteria Optimization**: Pareto-optimal solutions
- **Stochastic Models**: Uncertainty handling
- **Real-time Updates**: Live traffic and incident data

## 📚 Academic Context

### Learning Objectives
- **Graph Theory**: Practical application of graph algorithms
- **Algorithm Analysis**: Understanding time/space complexity
- **Software Engineering**: Large-scale application design
- **Problem Solving**: Real-world optimization challenges

### Skills Demonstrated
- **C# Programming**: Advanced language features and patterns
- **Data Structures**: Efficient graph representations
- **Algorithm Implementation**: From theory to working code
- **Software Architecture**: Modular, maintainable design
- **User Interface**: Console-based interaction design

## 🤝 Contributing

This is an academic project, but contributions are welcome for educational purposes:

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📄 License

This project is created for academic purposes. Feel free to use it for learning and educational activities.

## 👥 Author

**Academic Project**
- Implementation of graph algorithms for disaster response optimization
- Focused on practical application of computer science concepts
- Demonstrates software engineering best practices

---

**Note**: This system is designed for educational and simulation purposes. For actual emergency response systems, additional safety measures, redundancy, and real-world validation would be required.