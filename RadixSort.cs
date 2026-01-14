using sorting_algoritmy;
using System;
using System.Collections.Generic;
using System.Diagnostics;

public class RadixSort : ISorter
{
    public string Name => "Radix Sort";

    public void Sort<T>(T[] array) where T : IComparable<T>
    {
        Stopwatch sw = Stopwatch.StartNew();
        if (typeof(T) != typeof(int))
        {
            Array.Sort(array);
            return;
        }

        int[] intArray = array as int[];
        int min = intArray[0];
        int max = intArray[0];

        for (int i = 1; i < intArray.Length; i++)
        {
            if (intArray[i] < min) 
                min = intArray[i];
            if (intArray[i] > max) 
                max = intArray[i];
        }

        if (min < 0)
        {
            for (int i = 0; i < intArray.Length; i++)
                intArray[i] -= min;

            max -= min;
        }

        for (int exp = 1; max / exp > 0; exp *= 10)
        {
            CountSort(intArray, exp);
        }

        if (min < 0)
        {
            for (int i = 0; i < intArray.Length; i++)
                intArray[i] += min;
        }
        Console.WriteLine($"Time: {sw.Elapsed}");
    }

    private void CountSort(int[] array, int exp)
    {
        int n = array.Length;
        int[] output = new int[n];
        int[] count = new int[10];

        for (int i = 0; i < 10; i++) 
            count[i] = 0;

        for (int i = 0; i < n; i++)
            count[(array[i] / exp) % 10]++;

        for (int i = 1; i < 10; i++)
            count[i] += count[i - 1];

        for (int i = n - 1; i >= 0; i--)
        {
            int digit = (array[i] / exp) % 10;
            output[count[digit] - 1] = array[i];
            count[digit]--;
        }

        for (int i = 0; i < n; i++)
            array[i] = output[i];
    }
}