using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADvC_01.ADv
{
    public static class Helper
    {
        public static void ReverseOrder(ArrayList arrayList)
        {
            int left = 0, right = arrayList.Count - 1;

            while (left < right)
            {
                object temp = arrayList[left];
                arrayList[left] = arrayList[right];
                arrayList[right] = temp;
                left++;
                right--;
            }
        }


        public static List<int> GetEvenNumber(List<int> list)
        {

            List<int> result = new List<int>();

            foreach (int i in list)
            {
                if (i % 2 == 0)
                {
                    result.Add(i);
                }
            }

            return result;
        }
    }
}
