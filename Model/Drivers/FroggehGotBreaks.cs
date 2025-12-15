using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class FroggehGotBreaks : IData
    {
        public string Name { get; set; }

        public double Time { get; set; }

        public void Add(List<IData> List)
        {
            foreach (var ptb in List.Cast<FroggehGotBreaks>().Where(ptb => ptb.Name == Name))
            {
                ptb.Time += Time;
                return;
            }
            List.Add(this);
        }

        public string BestFroggeh(List<IData> List)
        {
            double Time = 0.5;
            string name = "";
            foreach (var x in List.Cast<FroggehGotBreaks>().Where(x => Time > x.Time))
            {
                Time = x.Time;
                name = x.Name;
            }
            return name;
        }
    }
}