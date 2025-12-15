using System.Collections.Generic;
using System.Linq;
using Model;

namespace WPF_Edition
{
    public class Racetimes : IData
    {
        public string Name { get; set; }
        public int Performance { get; set; }
        public int Speed { get; set; }
        public Track Track { get; set; }
        public void Add(List<IData> list)
        {
            list.Add(this);
        }

        public string BestFroggeh(List<IData> list)
        {
            int fastestTotal = 0;
            string trackName = "";
            string name = "";
            foreach (var x in list.Cast<Racetimes>()
                .Where(x => x.Performance * x.Speed > fastestTotal))
            {
                fastestTotal = x.Performance * x.Speed;
                trackName = x.Track.Name;
                name = x.Name;
            }
            string nameAndTrack = $"{name} in the track {trackName}";
            return nameAndTrack;
        }
    }
}
