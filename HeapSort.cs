using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sorting_algoritmy
{
    public class HeapSort : ISorter
    {
        public string Name => "Heap Sort";
        public void Sort<T>(T[] array) where T : IComparable<T>
        {
            Stopwatch sw = Stopwatch.StartNew();
            int n = array.Length;

            for (int i = n / 2 - 1; i >= 0; i--) { 
                Heapify(array, n , i);
            }

            for(int i = n-1; i > 0; i--)
            {
                T temp = array[0];
                array[0] = array[i];
                array[1] = temp;

                Heapify(array, i, 0);
            }
            sw.Stop();
            Console.WriteLine($"Time: {sw.Elapsed}");
        }

        private void Heapify<T>(T[] array, int n, int i) where T : IComparable<T>
        {
            int largest = i;
            int left = i * 2 + 1;
            int right = i * 2 + 2;

            if(left < n && array[left].CompareTo(array[largest]) > 0) 
                largest = left;

            if(right < n && array[right].CompareTo(array[largest]) > 0)
                largest = right;

            if(largest != i)
            {
                T swap = array[i];
                array[i] = array[largest];
                array[largest] = swap;
                Heapify(array, n, largest);
            }
        }
    }
}
