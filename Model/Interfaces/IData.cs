using System.Collections.Generic;

namespace Model
{
    public interface IData
    {
        string Name { get; set; }

        void Add(List<IData> list);

        string BestFroggeh(List<IData> list);
    }
}