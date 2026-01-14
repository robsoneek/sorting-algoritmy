using System.Diagnostics;

namespace sorting_algoritmy
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int[] integers = LoadDataInt("random_integers_10M.txt");
            //Console.WriteLine($"Loaded {integers.Length} numbers");

            string[] text = LoadDataString("random_words_10M.txt");
            Console.WriteLine($"Loaded {text.Length} lines");

            List<ISorter> sorters = new List<ISorter>()
            {
                new InsertionSort(),
                new SelectionSort(),
                new BubbleSort(),
                //new QuickSort(),
                //new MergeSort(),
                //new HeapSort(),
                //new RadixSort()
            };

            foreach(var sorter in sorters)
            {
                Console.WriteLine($"Testing {sorter.Name}");
                //int[] dataClone = (int[])integers.Clone();
                string[] dataClone = (string[])text.Clone();
                GC.Collect();
                GC.WaitForPendingFinalizers();

                Stopwatch sw = new Stopwatch();
                sw.Start();
                sorter.Sort(dataClone);
                sw.Stop();

            }
        }

        static int[] LoadDataInt(string path)
        {
            var list = new List<int>(10000000);

            if (!File.Exists(path))
            {
                Console.WriteLine($"{path} doesn't exist!");
                return new int[0];
            }

            using (StreamReader sr = new StreamReader(path))
            {
                string line;
                while ((line = sr.ReadLine()) != null) 
                {
                    if(int.TryParse(line, out int number))
                        list.Add(number);
                }
            }
            return list.ToArray();
        }

        static string[] LoadDataString(string path) 
        {
            var list = new List<string>(10000000);

            if (!File.Exists(path))
            {
                Console.WriteLine($"{path} doesn't exist!");
                return new string[0];
            }

            using (StreamReader sr = new StreamReader(path))
            {
                string line;
                while((line = sr.ReadLine()) != null)
                {
                    list.Add(line);
                }
            }
            return list.ToArray();
        }
    }
}
