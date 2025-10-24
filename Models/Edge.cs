using System;

namespace DisasterResponseNetwork.Models
{
 public class Edge
 {
 public Node Source { get; set; }
 public Node Target { get; set; }
 public double Weight { get; set; }
 public int Capacity { get; set; }
 public bool IsBlocked { get; set; }
 public int NumberOfLanes { get; set; }

 public Edge(Node source, Node target, double weight, int capacity, int numberOfLanes =2)
 {
 Source = source ?? throw new ArgumentNullException(nameof(source));
 Target = target ?? throw new ArgumentNullException(nameof(target));
 Weight = weight;
 Capacity = capacity;
 IsBlocked = false;
 NumberOfLanes = numberOfLanes;
 }

 public double EffectiveWeight => IsBlocked ? double.MaxValue : Weight;

 public int EffectiveCapacity => IsBlocked ?0 : Capacity;

 public override string ToString()
 {
 string status = IsBlocked ? " [BLOCKED]" : "";
 return $"{Source.Name} -> {Target.Name} (Time: {Weight}min, Capacity: {Capacity}){status}";
 }
 }
}