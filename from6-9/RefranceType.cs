using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.from6_10
{
    internal class RefranceType<T> where T : class 
    
    {
        //Q8: What is the 'class' constraint? Write an example.
        //'class' constraint allow only reference types [T allow null ]
        private T? _Item;
        public void Set(T item) 
        {
            _Item = item;
        }


    }
}
