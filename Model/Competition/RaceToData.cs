using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class RaceToData<T> where T : IData
    {
        private List<IData> _list = new List<IData>();

        public List<IData> GetList()
        {
            return _list;
        }

        public void AddItemToList(T item)
        {
            item.Add(_list);
        }

        public void Reset()
        {
            _list = new List<IData>();
        }

        public string GetBest(List<IData> _newlist)
        {
            return _newlist.Any() ? _newlist[0].BestFroggeh(_newlist) : "To be determined";
        }
    }
}