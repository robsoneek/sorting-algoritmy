using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sorting_algoritmy
{
    public interface ISorter
    {
        string Name { get; }
        void Sort<T>(T[] array) where T : IComparable<T>;

    }
}
