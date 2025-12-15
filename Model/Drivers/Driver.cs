using System;

namespace Model
{
    public class Driver : IParticipant
    {
        public Driver(String Name, TeamColors teamColor, IEquipment _equipment)
        {
            this.Name = Name;
            this.teamColors = teamColor;
            equipment = _equipment;
            points = 0;
        }

        public string Name { get; set; }

        public int points { get; set; }

        public TeamColors teamColors { get; set; }

        public IEquipment equipment { get; set; }
    }
}