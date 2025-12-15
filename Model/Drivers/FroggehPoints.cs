using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class FroggehPoints : IData
    {
        public string Name { get; set; }

        public int Points { get; set; }

        public void Add(List<IData> list)
        {
            foreach (var x in list.Cast<FroggehPoints>()
                .Where(x => x.Name == Name))
            {
                x.Points += Points;
                return;
            }
            list.Add(this);
        }

        public string BestFroggeh(List<IData> list)
        {
            int highestScore = 0;
            string name = "";
            foreach (var x in list.Cast<FroggehPoints>()
                .Where(x => x.Points > highestScore))
            {
                highestScore = x.Points;
                name = x.Name;
            }
            return name;
        }
    }
}