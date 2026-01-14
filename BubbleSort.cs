using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sorting_algoritmy
{
    public class BubbleSort : ISorter
    {
        public string Name => "Bubble Sort";

        public void Sort<T>(T[] array) where T : IComparable<T>
        {
            SortOneHour(array, TimeSpan.FromMinutes(5));
        }

        public double SortOneHour<T>(T[] array, TimeSpan timeLimit) where T : IComparable<T>
        {
            Stopwatch sw = Stopwatch.StartNew();
            int n = array.Length;
            bool swapped;

            for (int i = 0; i < n-1; i++)
            {
                swapped = false;
                if (sw.Elapsed > timeLimit)
                {
                    sw.Stop();
                    double percentDone = ((double)i / n) * 100;
                    Console.WriteLine($"Algorithm ended after {sw.Elapsed}");
                    Console.WriteLine($"Sorted: {i} out of {n} elements ({percentDone:F4}%)");
                    return percentDone;
                }
                for (int j = 0; j < n - 1 - i; j++) 
                {
                    if (array[j].CompareTo(array[j + 1]) > 0)
                    {
                        T temp = array[j];
                        array[j] = array[j + 1];
                        array[j + 1] = temp;
                        swapped = true;
                    }
                }

                if (!swapped)
                    break;
            }
            sw.Stop();
            return 100.0;
        }
    }
}
