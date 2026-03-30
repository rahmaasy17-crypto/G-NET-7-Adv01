using ConsoleApp1.from11_15;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.from15_20
{
    internal interface Icovariance<out T>
    {
        //Q15: What is covariance? Explain the 'out' keyword.

        // Covariance allows you to use a more derived type than originally specified.Marked with out keyword.T can only appear in output positions[return values only]
      
            T Produce();  
                               }

        class DogGenerator : Icovariance<Dog>
        {
            public Dog Produce() => new Dog();
        }


    }

