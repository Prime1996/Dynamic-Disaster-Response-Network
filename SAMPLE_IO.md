# Sample Input and Output Documentation

This document provides examples of the system's input requirements and expected outputs for the Dynamic Disaster Response Network Optimization system.

## 📥 Input Examples

### 1. System Initialization (Automatic)
The system automatically initializes the Atlanta network with predefined nodes and edges:

**Automatic Inputs:**
- 15 nodes (9 emergency stations + 6 disaster zones)
- 26 bidirectional roads with random travel times and capacities
- Random disaster zone priorities (1-5 scale)

### 2. Interactive Menu Inputs

#### Finding Shortest Paths
```
Input: Source node selection
Example: "FS1" (Downtown Fire Station)

Available nodes:
  FS1: Downtown Fire Station (FireStation)
  FS2: Midtown Fire Station (FireStation)
  FS3: Buckhead Fire Station (FireStation)
  H1: Grady Hospital (Hospital)
  H2: Emory Hospital (Hospital)
  H3: Piedmont Hospital (Hospital)
  PS1: Downtown Police HQ (PoliceStation)
  PS2: Zone 2 Police (PoliceStation)
  PS3: Buckhead Police (PoliceStation)
  DZ1: Airport District (DisasterZone)
  DZ2: Industrial Zone (DisasterZone)
  DZ3: Historic District (DisasterZone)
  DZ4: Shopping Center (DisasterZone)
  DZ5: Residential Area A (DisasterZone)
  DZ6: Residential Area B (DisasterZone)

Enter source node ID: FS1
```

#### Resource Allocation Strategy Selection
```
Input: Strategy choice
Example: "3" (Hybrid approach)

Available Resources:
  FireStation: 30 units
  Hospital: 40 units
  PoliceStation: 35 units

Allocation Strategies:
1. Priority-Based (zones with higher priority get resources first)
2. Proximity-Based (zones closer to stations get resources first)  
3. Hybrid (combines priority and proximity)

Select strategy (1-3): 3
```

#### Network Capacity Analysis
```
Input: Source and sink node selection
Example: Source "FS1", Sink "DZ2"

Available nodes:
  [Same list as above]

Enter source node ID: FS1
Enter sink node ID: DZ2
```

#### Road Closure Simulation
```
Input: Road selection for closure
Example: "3" (FS2 ↔ H2 road)

Available roads (showing first 10):
  1. Downtown Fire Station ↔ Grady Hospital
  2. Downtown Fire Station ↔ Downtown Police HQ
  3. Midtown Fire Station ↔ Emory Hospital
  4. Midtown Fire Station ↔ Zone 2 Police
  5. Buckhead Fire Station ↔ Piedmont Hospital
  6. Buckhead Fire Station ↔ Buckhead Police
  7. Grady Hospital ↔ Downtown Police HQ
  8. Grady Hospital ↔ Airport District
  9. Emory Hospital ↔ Zone 2 Police
  10. Emory Hospital ↔ Shopping Center

Select road to close (1-10): 3
```

#### Zone Priority Update
```
Input: Zone ID and new priority
Example: Zone "DZ1", Priority "5"

Disaster Zones:
  DZ1: Airport District (Priority: 2)
  DZ2: Industrial Zone (Priority: 4)
  DZ3: Historic District (Priority: 1)
  DZ4: Shopping Center (Priority: 3)
  DZ5: Residential Area A (Priority: 5)
  DZ6: Residential Area B (Priority: 2)

Enter zone ID to update: DZ1
Enter new priority (1-5): 5
```

## 📤 Output Examples

### 1. System Initialization Output
```
╔══════════════════════════════════════════════════════════════════════════════╗
║                  DYNAMIC DISASTER RESPONSE NETWORK OPTIMIZATION             ║
║                              Graph Algorithms Project                        ║
║                                                                              ║
║  Algorithms Implemented:                                                     ║
║  • Dijkstra's Algorithm - Shortest Path Finding                             ║
║  • Greedy Algorithm - Resource Allocation                                   ║
║  • Edmonds-Karp Algorithm - Maximum Flow                                    ║
║                                                                              ║
║  Network: Simulated Atlanta Emergency Response Infrastructure               ║
╚══════════════════════════════════════════════════════════════════════════════╝

Initializing Disaster Response Network System...

Initializing Atlanta Disaster Response Network...
Network initialized: 15 nodes, 26 roads
System initialized successfully in 12ms

================================================================================
                    DISASTER RESPONSE NETWORK OVERVIEW
================================================================================
│ Total Nodes: 15             │ Total Roads: 26             │
│ Emergency Stations: 9       │ Disaster Zones: 6           │
│ Blocked Roads: 0            │ Network Capacity: 12450     │
────────────────────────────────────────────────────────────────────────────────

FireStations:
┌─────────────────────────────────────────────────────────────────┐
│ ID   │ Name                    │ Priority │ Resources │
├─────────────────────────────────────────────────────────────────┤
│ FS1  │ Downtown Fire Station   │ N/A      │ 15        │
│ FS2  │ Midtown Fire Station    │ N/A      │ 12        │
│ FS3  │ Buckhead Fire Station   │ N/A      │ 10        │
└─────────────────────────────────────────────────────────────────┘

Hospitals:
┌─────────────────────────────────────────────────────────────────┐
│ ID   │ Name                    │ Priority │ Resources │
├─────────────────────────────────────────────────────────────────┤
│ H1   │ Grady Hospital          │ N/A      │ 25        │
│ H2   │ Emory Hospital          │ N/A      │ 20        │
│ H3   │ Piedmont Hospital       │ N/A      │ 18        │
└─────────────────────────────────────────────────────────────────┘

PoliceStations:
┌─────────────────────────────────────────────────────────────────┐
│ ID   │ Name                    │ Priority │ Resources │
├─────────────────────────────────────────────────────────────────┤
│ PS1  │ Downtown Police HQ      │ N/A      │ 20        │
│ PS2  │ Zone 2 Police           │ N/A      │ 15        │
│ PS3  │ Buckhead Police         │ N/A      │ 12        │
└─────────────────────────────────────────────────────────────────┘

DisasterZones:
┌─────────────────────────────────────────────────────────────────┐
│ ID   │ Name                    │ Priority │ Resources │
├─────────────────────────────────────────────────────────────────┤
│ DZ1  │ Airport District        │ 4        │ N/A       │
│ DZ2  │ Industrial Zone         │ 5        │ N/A       │
│ DZ3  │ Historic District       │ 2        │ N/A       │
│ DZ4  │ Shopping Center         │ 3        │ N/A       │
│ DZ5  │ Residential Area A      │ 4        │ N/A       │
│ DZ6  │ Residential Area B      │ 1        │ N/A       │
└─────────────────────────────────────────────────────────────────┘
```

### 2. Shortest Path Analysis Output
```
====================================================================================================
                           SHORTEST PATHS FROM DOWNTOWN FIRE STATION
====================================================================================================
┌──────────────────────────────────────────────────────────────────────────────────────────────┐
│ Destination                │ Distance (min) │ Path                                      │
├──────────────────────────────────────────────────────────────────────────────────────────────┤
│ Downtown Police HQ         │ 3.2            │ Downtown Fire Station -> Downtown Pol... │
│ Grady Hospital             │ 5.5            │ Downtown Fire Station -> Grady Hospital  │
│ Historic District          │ 8.1            │ Downtown Fire Station -> Historic Dis... │
│ Midtown Fire Station       │ 8.9            │ Downtown Fire Station -> Midtown Fire... │
│ Grady Hospital             │ 10.2           │ Downtown Fire Station -> Downtown Pol... │
│ Emory Hospital             │ 14.7           │ Downtown Fire Station -> Downtown Pol... │
│ Airport District           │ 16.8           │ Downtown Fire Station -> Airport District│
│ Shopping Center            │ 18.9           │ Downtown Fire Station -> Downtown Pol... │
│ Industrial Zone            │ 19.4           │ Downtown Fire Station -> Downtown Pol... │
│ Residential Area A         │ 21.2           │ Downtown Fire Station -> Downtown Pol... │
│ Buckhead Fire Station      │ 22.1           │ Downtown Fire Station -> Midtown Fire... │
│ Piedmont Hospital          │ 23.8           │ Downtown Fire Station -> Midtown Fire... │
│ Buckhead Police            │ 24.4           │ Downtown Fire Station -> Midtown Fire... │
│ Residential Area B         │ 30.7           │ Downtown Fire Station -> Midtown Fire... │
└──────────────────────────────────────────────────────────────────────────────────────────────┘

Execution Time: 3ms
```

### 3. Resource Allocation Output
```
========================================================================================================================
                                    RESOURCE ALLOCATION RESULTS (Hybrid)
========================================================================================================================
┌────────────────────────────────────────────────────────────────────────────────────────────────────────────────┐
│ Zone                     │ Priority │ Fire │ Medical │ Police │ Total │ Fulfillment │
├────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ Industrial Zone          │ 5        │ 10   │ 12      │ 10     │ 32    │ 100.0%      │
│ Airport District         │ 4        │ 8    │ 9       │ 8      │ 25    │ 100.0%      │
│ Residential Area A       │ 4        │ 8    │ 9       │ 8      │ 25    │ 100.0%      │
│ Shopping Center          │ 3        │ 6    │ 7       │ 6      │ 19    │ 100.0%      │
│ Historic District        │ 2        │ 0    │ 3       │ 3      │ 6     │ 50.0%       │
│ Residential Area B       │ 1        │ 0    │ 0       │ 0      │ 0     │ 0.0%        │
└────────────────────────────────────────────────────────────────────────────────────────────────────────────────┘

Summary:
  Total Zones Served: 5
  Average Fulfillment: 75.0%

Remaining Resources:
  Hospital: 0

Execution Time: 2ms
```

### 4. Maximum Flow Analysis Output
```
====================================================================================================
                        MAXIMUM FLOW: Downtown Fire Station → Industrial Zone
====================================================================================================
Maximum Flow: 847 units
Number of Flow Paths: 3

Flow Paths:
┌────────────────────────────────────────────────────────────────────────────────┐
│ Path                                                            │ Flow │
├────────────────────────────────────────────────────────────────────────────────┤
│ Downtown Fire Station -> Grady Hospital -> Airport Distri...   │ 312  │
│ Downtown Fire Station -> Downtown Police HQ -> Zone 2 Pol...   │ 298  │
│ Downtown Fire Station -> Historic District -> Shopping Cen...   │ 237  │
└────────────────────────────────────────────────────────────────────────────────┘

Execution Time: 8ms
```

### 5. Complete Network Analysis Output
```
=== COMPREHENSIVE NETWORK ANALYSIS ===
Running all algorithms for complete system evaluation...

[Resource Allocation Results - same format as above]

=== NETWORK CAPACITY ANALYSIS ===
Total Network Capacity: 12450 units
Average Station-to-Zone Capacity: 423.7 units
Network Efficiency: 3.4%

Top 10 Station-to-Zone Capacities:
┌────────────────────────────────────────────────────────────────────────────────┐
│ Station                  │ Zone                     │ Capacity │
├────────────────────────────────────────────────────────────────────────────────┤
│ Grady Hospital           │ Airport District         │ 892      │
│ Downtown Police HQ       │ Shopping Center          │ 756      │
│ Midtown Fire Station     │ Industrial Zone          │ 689      │
│ Emory Hospital           │ Residential Area A       │ 634      │
│ Zone 2 Police            │ Residential Area B       │ 578      │
│ Buckhead Fire Station    │ Historic District        │ 523      │
│ Piedmont Hospital        │ Residential Area B       │ 467      │
│ Buckhead Police          │ Airport District         │ 412      │
│ Downtown Fire Station    │ Industrial Zone          │ 378      │
│ Grady Hospital           │ Shopping Center          │ 334      │
└────────────────────────────────────────────────────────────────────────────────┘

Total Analysis Time: 187ms
```

### 6. Road Closure Impact Analysis Output
```
================================================================================
                        ROAD CLOSURE IMPACT ANALYSIS
================================================================================
Closed Road: Midtown Fire Station ↔ Emory Hospital
Impact on Resource Allocation: -8.3%
Impact on Network Capacity: -127.4 units
Significant Impact: YES

Analysis Time: 94ms
```

### 7. Zone Priority Update Output
```
=== UPDATE ZONE PRIORITY ===
Dynamically change disaster zone priorities

Disaster Zones:
  DZ1: Airport District (Priority: 4)
  DZ2: Industrial Zone (Priority: 5)
  DZ3: Historic District (Priority: 2)
  DZ4: Shopping Center (Priority: 3)
  DZ5: Residential Area A (Priority: 4)
  DZ6: Residential Area B (Priority: 1)

Enter zone ID to update: DZ1
Enter new priority (1-5): 5
Priority updated successfully for DZ1

Updated Resource Allocation:
[Shows new allocation table with updated priorities]
```

### 8. Performance Metrics Output
```
================================================================================
                        ALGORITHM PERFORMANCE METRICS
================================================================================
┌─────────────────────────────────────────────────────────────────────────┐
│ Algorithm                    │ Time (ms) │ Complexity     │
├─────────────────────────────────────────────────────────────────────────┤
│ Dijkstra                     │ 3         │ O((V+E)logV)   │
│ Greedy Allocation            │ 2         │ O(N log N)     │
│ Edmonds-Karp                 │ 8         │ O(V*E²)        │
│ Network Analysis             │ 187       │ Combined       │
└─────────────────────────────────────────────────────────────────────────┘
```

### 9. Interactive Menu Output
```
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

## 🔧 Input Validation

### Valid Inputs
- **Node IDs**: FS1-FS3, H1-H3, PS1-PS3, DZ1-DZ6
- **Menu Choices**: 1-9
- **Strategy Choices**: 1-3
- **Priority Values**: 1-5
- **Road Selections**: 1-10 (or available range)

### Invalid Input Handling
```
Examples of error messages:

Invalid source node ID.
Invalid choice. Please select a number between 1 and 9.
Invalid priority. Must be between 1 and 5.
No edge found between FS1 and DZ99
Priority must be between 1 and 5

Error: Node DZ99 not found
Press any key to continue...
```

## 📊 Performance Benchmarks

### Typical Execution Times (15-node network)
- **System Initialization**: 10-20 ms
- **Dijkstra Single Source**: 1-5 ms
- **Dijkstra All Pairs**: 15-30 ms
- **Greedy Allocation**: 1-3 ms
- **Edmonds-Karp Single Flow**: 5-15 ms
- **Complete Network Analysis**: 50-200 ms
- **Road Closure Impact**: 80-150 ms

### Memory Usage
- **Base Network**: ~2-5 MB
- **Algorithm Execution**: Additional 1-3 MB
- **Result Storage**: ~500 KB - 1 MB

This documentation provides comprehensive examples of all system inputs and outputs, helping users understand exactly what to expect when interacting with the Dynamic Disaster Response Network Optimization system.