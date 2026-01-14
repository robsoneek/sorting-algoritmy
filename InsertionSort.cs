using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sorting_algoritmy
{
    public class InsertionSort : ISorter
    {
        public string Name => "Insertion Sort";

        public void Sort<T>(T[] array) where T : IComparable<T>
        {
            SortOneHour(array, TimeSpan.FromMinutes(5));
        }

        public double SortOneHour<T>(T[] array, TimeSpan timeLimit) where T : IComparable<T>
        {
            Stopwatch sw = Stopwatch.StartNew();
            int n = array.Length;

            for (int i = 1; i < n; i++)
            {
                if (i%1000 == 0 && sw.Elapsed > timeLimit)
                {
                    sw.Stop();
                    double percentDone = ((double)i / n) * 100;
                    Console.WriteLine($"Algorithm ended after {sw.Elapsed}");
                    Console.WriteLine($"Sorted: {i} out of {n} elements ({percentDone:F4}%)");
                    return percentDone;
                }
                T key = array[i];
                int j;
                
                for(j = i-1; j >= 0; j--)
                {
                    if (array[j].CompareTo(key) > 0)
                        array[j + 1] = array[j];
                    else
                        break;
                }
                array[j + 1] = key;
            }
            sw.Stop();
            return 100.0;
        }
    }
}
