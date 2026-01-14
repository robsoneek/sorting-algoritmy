using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sorting_algoritmy
{
    public class QuickSort : ISorter
    {
        public string Name => "Quick Sort";
        public void Sort<T>(T[] array) where T : IComparable<T>
        {
            Stopwatch sw = Stopwatch.StartNew();
            SortRecursive(array, 0, array.Length - 1);
            sw.Stop();
            Console.WriteLine($"Time: {sw.Elapsed}");
        }

        private void SortRecursive<T>(T[] array, int left, int right) where T : IComparable<T>
        {
            T pivot = array[(left + right) / 2];

            int i = left;
            int j = right;

            while (i <= j) 
            {
                while (array[i].CompareTo(pivot) < 0)
                    i++;

                while (array[j].CompareTo(pivot) > 0) 
                    j--;

                if(i<= j)
                {
                    T temp = array[i];
                    array[i] = array[j];
                    array[j] = temp;
                    i++;
                    j--;
                }
            }

            if(left < j)
                SortRecursive(array, left, j);
            if(i < right) 
                SortRecursive(array, i, right);
        }
    }
}
