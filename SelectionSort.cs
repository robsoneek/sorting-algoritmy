using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sorting_algoritmy
{
    public class SelectionSort : ISorter
    {
        public string Name => "Selection Sort";

        public void Sort<T>(T[] array) where T : IComparable<T>
        {
            SortOneHour(array, TimeSpan.FromMinutes(5));
        }

        public double SortOneHour<T>(T[] array, TimeSpan timeLimit) where T : IComparable<T>
        {
            Stopwatch sw = Stopwatch.StartNew();
            int n = array.Length;

            for (int i = 0; i < n-1; i++)
            {
                if (sw.Elapsed > timeLimit)
                {
                    sw.Stop();
                    double percentDone = ((double)i / n) * 100;
                    Console.WriteLine($"Algorithm ended after {sw.Elapsed}");
                    Console.WriteLine($"Sorted: {i} out of {n} elements ({percentDone:F4}%)");
                    return percentDone;
                }

                int minIndex = i;

                for (int j = i + 1; j < n; j++) 
                {
                    if (array[j].CompareTo(array[minIndex]) < 0)
                        minIndex = j;
                }
                T temp = array[i];
                array[i] = array[minIndex];
                array[minIndex] = temp;
            }
            sw.Stop();
            return 100.0;
        }
    }
}
