using System;
using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class FroggehSectionSpeed : IData
    {
        public string Name { get; set; }

        public Section Section { get; set; }

        public Double Time { get; set; }

        public void Add(List<IData> list)
        {
            foreach (var x in list.Cast<FroggehSectionSpeed>()
                .Where(x => x.Name == Name))
            {
                x.Time += 0.5;
                return;
            }
            list.Add(this);
        }

        public string BestFroggeh(List<IData> list)
        {
            string result = "";
            Double Time = 0.5;
            foreach (var x in list.Cast<FroggehSectionSpeed>()
                .Where(x => Time > x.Time))
            {
                Time = x.Time;
                result = x.Name;
            }
            return result;
        }
    }
}