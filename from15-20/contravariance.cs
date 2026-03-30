using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.from15_20
{

    //  Q16: What is contravariance? Explain the 'in' keyword
    //  Contravariance allows you to use a less derived type than originally specified.Marked with in keyword.T can only appear in input positions.
    class MyAnimal
    {
        public void Speak() => Console.WriteLine("Animal sound");
    }

    class MyDog : MyAnimal
    {
    }



}
