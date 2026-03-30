using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.from10_15
{
    class SafeList<T>
    {
        private T[] arr = new T[10];
        public T Get(int index)
        {
            if (index < 0 || index >= arr.Length)
                return default;

            return arr[index];
        }
    }
}
