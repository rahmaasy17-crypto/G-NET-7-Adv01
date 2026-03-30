using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.from2_5
{
    //Q3
    //multiple type parameters mean that genaric class can have more than 1 type parameter 
    internal class Multiparameter<TKey, TValue>
    {
        private TKey key;
        private TValue value;
        public Multiparameter(TKey Key, TValue Value)
        {
           key= Key;
            value= Value;   
        }
        public override string ToString()
        {
            return $"key is {key} and his name is {value}";
        }
    }
}
