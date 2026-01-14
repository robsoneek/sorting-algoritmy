using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sorting_algoritmy
{
    public class MergeSort : ISorter
    {
        public string Name => "Merge Sort";
        public void Sort<T>(T[] array) where T : IComparable<T>
        {
            Stopwatch sw = Stopwatch.StartNew();
            T[] tempArray = new T[array.Length];
            SortRecursive(array, tempArray, 0, array.Length - 1);
            sw.Stop();
            Console.WriteLine($"Time: {sw.Elapsed}");
        }

        private void SortRecursive<T>(T[] array, T[] tempArray, int left, int right) where T : IComparable<T>
        {
            if (left >= right)
                return;

            int mid = (left + right) / 2;

            SortRecursive(array, tempArray, left, mid);
            SortRecursive(array, tempArray, mid+1, right);
            Merge(array, tempArray, left, mid, right);
        }

        private void Merge<T>(T[] array, T[] tempArray, int left, int mid, int right) where T : IComparable<T> 
        {
            int i = left;
            int j = mid + 1;
            int k = left;

            while (i<=mid && j<= right)
            {
                if (array[i].CompareTo(array[j]) <= 0) {
                    tempArray[k] = array[i];
                    i++;
                }
                else
                {
                    tempArray[k] = array[j];
                    j++;
                }
                k++;
            }

            while(i<= mid)
            {
                tempArray[k] = array[i];
                i++;
                k++;
            }

            while (j<= right)
            {
                tempArray[k] = array[j];
                j++;
                k++;
            }

            for(int x = left; x <= right; x++)
                array[x] = tempArray[x];
        }
    }
}
