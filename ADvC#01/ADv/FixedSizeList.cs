using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADvC_01.ADv
{
    public class FixedSizeList<T> : IEnumerable<T>
    {
        public int Capacity { get; set; }

        public List<T> List { get; set; }

        public FixedSizeList(int capacity)
        {
            Capacity = capacity;

            List = new List<T>(capacity);
        }

        public void Add(T item)
        {
            if (List.Count >= Capacity)
            {
                throw new InvalidOperationException("List has Reached it's Maximum");
            }

            List.Add(item);
        }

        public T Get(int index)
        {

            if (index < 0 || index >= List.Count)
            {
                throw new InvalidOperationException("Index is Out Of Range");
            }

            return List[index];
        }

        public IEnumerator<T> GetEnumerator()
        {
            return List.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
