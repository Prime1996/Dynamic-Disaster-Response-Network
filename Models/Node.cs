using System;
using System.Collections.Generic;
using System.Linq;

namespace DisasterResponseNetwork.Models
{
 public class Node
 {
 public string Id { get; set; }
 public string Name { get; set; }
 public NodeType Type { get; set; }
 public int Priority { get; set; }
 public int ResourceCapacity { get; set; }
 public double Latitude { get; set; }
 public double Longitude { get; set; }

 public Node(string id, string name, NodeType type, int priority =0, int resourceCapacity =0)
 {
 Id = id ?? throw new ArgumentNullException(nameof(id));
 Name = name ?? throw new ArgumentNullException(nameof(name));
 Type = type;
 Priority = priority;
 ResourceCapacity = resourceCapacity;
 }

 public override string ToString()
 {
 return $"{Name} ({Type})";
 }

 public override bool Equals(object? obj)
 {
 return obj is Node node && Id == node.Id;
 }

 public override int GetHashCode()
 {
 return Id.GetHashCode();
 }
 }

 public enum NodeType
 {
 FireStation,
 Hospital,
 PoliceStation,
 DisasterZone
 }
}