using System.Collections.Generic;

namespace HospitalWayfinding.Models
{
    public class Node
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public double X { get; set; }
        public double Y { get; set; }
        public string Type { get; set; } = "Hallway"; // "Room", "Hallway", "Stairs", "Elevator", "Entrance"
        public List<string> Neighbors { get; set; } = new List<string>();
    }

    public class HospitalMapData
    {
        public List<Node> Nodes { get; set; } = new List<Node>();
    }
}
