using HospitalWayfinding.Models;
using System.Collections.Generic;

namespace HospitalWayfinding.Services
{
    public class MapService
    {
        public HospitalMapData GetMapData()
        {
            var nodes = new List<Node>
            {
                // Entrance
                new Node { Id = "entrance", Name = "Main Entrance", X = 320, Y = 820, Type = "Entrance", Neighbors = new List<string> { "lobby" } },
                
                // Lobby / Reception
                new Node { Id = "lobby", Name = "Reception Desk", X = 320, Y = 700, Type = "Room", Neighbors = new List<string> { "entrance", "main_junction" } },
                
                // Main Corridors
                new Node { Id = "main_junction", Name = "Grand Hallway", X = 500, Y = 500, Type = "Hallway", Neighbors = new List<string> { "lobby", "north_hall", "east_hall", "emergency_hall" } },
                
                // Emergency Wing
                new Node { Id = "emergency_hall", Name = "Emergency Corridor", X = 200, Y = 500, Type = "Hallway", Neighbors = new List<string> { "main_junction", "emergency" } },
                new Node { Id = "emergency", Name = "Emergency Room", X = 120, Y = 350, Type = "Room", Neighbors = new List<string> { "emergency_hall" } },
                
                // Radiology / Ward A
                new Node { Id = "north_hall", Name = "North Medical Wing", X = 500, Y = 250, Type = "Hallway", Neighbors = new List<string> { "main_junction", "ward_a", "radiology" } },
                new Node { Id = "ward_a", Name = "Patient Ward A", X = 600, Y = 150, Type = "Room", Neighbors = new List<string> { "north_hall" } },
                new Node { Id = "radiology", Name = "Radiology Dept", X = 400, Y = 150, Type = "Room", Neighbors = new List<string> { "north_hall" } },
                
                // Cafeteria / Ward B
                new Node { Id = "east_hall", Name = "East Service Hall", X = 750, Y = 500, Type = "Hallway", Neighbors = new List<string> { "main_junction", "cafeteria", "ward_b" } },
                new Node { Id = "cafeteria", Name = "Hospital Cafeteria", X = 850, Y = 400, Type = "Room", Neighbors = new List<string> { "east_hall" } },
                new Node { Id = "ward_b", Name = "Patient Ward B", X = 850, Y = 600, Type = "Room", Neighbors = new List<string> { "east_hall" } }
            };

            return new HospitalMapData { Nodes = nodes };
        }
    }
}
