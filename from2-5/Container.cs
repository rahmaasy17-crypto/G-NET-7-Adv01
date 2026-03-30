using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.from2_5
{
    //Q2
   public class Container<T>
    {
        private T[] _items;
        private int _top;
        public Container(int capacity)
        {
            _items = new T[capacity];
            _top = 0;
        }
        public void Add(T item)
        {
            if (_top < _items.Length)
                _items[_top++] = item;
        }
        public T Get(int index)
        {
            if (index >= 0&& index < _top)
                return _items[index];
            return default;
        }
    }
}
