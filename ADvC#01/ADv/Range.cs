using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADvC_01.ADv
{
    public class Range<T> where T : IComparable<T>
    {
        public T Max { get; set; }

        public T Min { get; set; }


        public Range(T min, T max)
        {
            Max = max;
            Min = min;
        }

        public bool IsInRange(T value)
        {
            return value.CompareTo(Min) >= 0 && value.CompareTo(Max) <= 0;
        }


        public T Length()
        {
            

            dynamic x = Max;
            dynamic y = Min;

            return x - y;
        }
    }
}
