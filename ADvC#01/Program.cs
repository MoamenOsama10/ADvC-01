using ADvC_01.ADv;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADvC_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //int[] array = { 5, 3, 8, 4, 2 };
            //OptimizedBubbleSort<int>.Sort(array);


            //foreach (var item in array)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region Q2

            //Range<int> range = new Range<int>(10, 20);

            //Console.WriteLine(range.IsInRange(9));


            //Console.WriteLine(range.Length());

            #endregion
            #region Q3

            var arraylist = new ArrayList() { 1, 2, 3, 4, 5 };

            Helper.ReverseOrder(arraylist);

            foreach (var item in arraylist)
            {
                Console.WriteLine(item);
            }

            #endregion
            #region Q4


            //List<int> list = new List<int> { 1, 2, 3, 4, 5, 6 };

            //var result = Helper.GetEvenNumber(list);

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region Q5
            //FixedSizeList<int> list = new FixedSizeList<int>(3);

            //list.Add(1);
            //list.Add(2);
            //list.Add(3);

            //foreach (var item in list)
            //{
            //    Console.WriteLine($"{item}, ");
            //}

            //list.Add(4);

            //Console.WriteLine(list.Get(2));






            #endregion


        }
    }
}
