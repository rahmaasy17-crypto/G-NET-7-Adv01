using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.from16_20
{
    //Q10:  What is the interface constraint? Write an example
    //Forces T to implement a specific interface
    interface IPrint
    {
        void Print();
    }
    class Message : IPrint
    {
        public void Print() => Console.WriteLine("Message is printed");
    }
    class Printer<T> where T : IPrint
    {
        public void Printing(T obj)
        {
            obj.Print();
        }
    }
}

