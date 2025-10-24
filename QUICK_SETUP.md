# Quick Setup Guide

## 🚀 Getting Started in 5 Minutes

### Prerequisites
- .NET 8.0 SDK or later
- Visual Studio 2022, VS Code, or any C# IDE
- Windows, macOS, or Linux

### Option 1: Visual Studio (Recommended)
1. **Open the solution**:
   ```
   Open DisasterResponseNetwork.sln in Visual Studio
   ```

2. **Build and run**:
   - Press `F5` or click "Start Debugging"
   - Or press `Ctrl+F5` for "Start Without Debugging"

### Option 2: Command Line
1. **Navigate to project directory**:
   ```bash
   cd C:\DisasterResponseNetwork
   ```

2. **Build the project**:
   ```bash
   dotnet build
   ```

3. **Run the application**:
   ```bash
   dotnet run
   ```

### Option 3: VS Code
1. **Open folder in VS Code**:
   ```bash
   code C:\DisasterResponseNetwork
   ```

2. **Install C# extension** (if not already installed)

3. **Open terminal in VS Code** (`Ctrl+```) and run:
   ```bash
   dotnet run
   ```

## 📋 What You'll See

Upon startup, the system will:

1. **Display welcome banner** with project information
2. **Initialize Atlanta network** (15 nodes, 26 roads)
3. **Show network overview** with statistics
4. **Present interactive menu** with 9 options

## 🎮 Try These First

### Quick Demo Sequence
1. **Start the program**
2. **Select option 5** - "Complete Network Analysis"
   - This runs all algorithms and shows comprehensive results
3. **Select option 6** - "Simulate Road Closure"  
   - Pick any road to see impact analysis
4. **Select option 7** - "Update Zone Priority"
   - Change a disaster zone priority from 1 to 5
5. **Select option 8** - "View Performance Metrics"
   - See execution times for all algorithms

### Expected Performance
- **System startup**: 10-20ms
- **Complete analysis**: 50-200ms  
- **Individual algorithms**: 1-15ms each
- **Memory usage**: 4-6MB total

## 🔧 Troubleshooting

### Common Issues

#### "dotnet command not found"
```bash
# Install .NET SDK from: https://dotnet.microsoft.com/download
# Verify installation:
dotnet --version
```

#### Build errors
```bash
# Clean and rebuild:
dotnet clean
dotnet build
```

#### Permission issues (Windows)
```bash
# Run as administrator or in user directory
```

### Verification Steps

1. **Check .NET version**:
   ```bash
   dotnet --version
   # Should show 8.0.x or later
   ```

2. **Verify project structure**:
   ```
   DisasterResponseNetwork/
   ├── DisasterResponseNetwork.csproj  ✓
   ├── Program.cs                      ✓  
   ├── Models/                         ✓
   ├── Core/                          ✓
   ├── Algorithms/                    ✓
   └── Services/                      ✓
   ```

3. **Test compilation**:
   ```bash
   dotnet build --configuration Release
   # Should complete without errors
   ```

## 📊 Sample Session

```
Expected output on first run:

╔══════════════════════════════════════════════════════════════════════════════╗
║                  DYNAMIC DISASTER RESPONSE NETWORK OPTIMIZATION             ║
║                              Graph Algorithms Project                        ║
╚══════════════════════════════════════════════════════════════════════════════╝

Initializing Disaster Response Network System...
Network initialized: 15 nodes, 26 roads
System initialized successfully in 12ms

[Network Overview Display]

============================================================
              DISASTER RESPONSE NETWORK - INTERACTIVE MENU
============================================================
1. View Network Overview
2. Find Shortest Paths (Dijkstra)  
3. Perform Resource Allocation (Greedy)
4. Analyze Network Capacity (Max Flow)
5. Complete Network Analysis
6. Simulate Road Closure
7. Update Zone Priority
8. View Performance Metrics
9. Exit
────────────────────────────────────────────────────────
Select option (1-9): 
```

## 🎯 Success Indicators

✅ **System is working correctly if you see**:
- Welcome banner displays properly
- Network initializes with 15 nodes, 26 roads
- Interactive menu appears with 9 options
- All algorithms execute within expected time ranges
- Results display in formatted tables

❌ **Something is wrong if you see**:
- Compilation errors or exceptions
- "No path found" for all route queries
- Execution times > 1000ms for simple operations
- Memory usage > 50MB
- Incomplete or corrupted output tables

## 📁 Project Structure

```
DisasterResponseNetwork/
├── 📄 DisasterResponseNetwork.sln     # Visual Studio solution
├── 📄 DisasterResponseNetwork.csproj  # Project configuration  
├── 📄 Program.cs                      # Main application entry point
├── 📄 README.md                       # Project documentation
├── 📄 SAMPLE_IO.md                    # Input/output examples
├── 📄 TECHNICAL_DOCS.md               # Technical documentation
├── 📄 QUICK_SETUP.md                  # This file
├── 📁 Models/
│   ├── 📄 Node.cs                     # Network node representation
│   └── 📄 Edge.cs                     # Network edge representation  
├── 📁 Core/
│   └── 📄 Graph.cs                    # Graph data structure
├── 📁 Algorithms/
│   ├── 📄 DijkstraAlgorithm.cs        # Shortest path algorithm
│   ├── 📄 GreedyResourceAllocator.cs  # Resource allocation algorithm
│   └── 📄 EdmondsKarpMaxFlow.cs       # Maximum flow algorithm
├── 📁 Services/
│   └── 📄 DisasterManager.cs          # Central coordination service
└── 📁 Utils/
    └── 📄 ConsoleDisplayHelper.cs     # Output formatting utilities
```

## 🏆 You're Ready!

The system is now fully operational. Explore the interactive menu to see all three algorithms in action:

- **Dijkstra's Algorithm** for shortest path finding
- **Greedy Algorithm** for resource allocation  
- **Edmonds-Karp Algorithm** for maximum flow analysis

Each algorithm includes performance monitoring, comprehensive error handling, and professional-quality output formatting.

Enjoy exploring the Dynamic Disaster Response Network Optimization system!