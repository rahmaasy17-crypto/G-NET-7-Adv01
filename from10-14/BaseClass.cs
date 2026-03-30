using ConsoleApp1.from16_20;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.from11_15
{
    
        //Q11: What is the base class constraint? Write an example.
        // ase class constraint force T to inherit from a base class.
        class Animal
        {
            public virtual void Eat() { Console.WriteLine("Animals are eating"); }
        }
        class Dog : Animal,IPrint
        { 
            public override void Eat( ) { Console.WriteLine("Dog is eating"); }

        public void Print()
        { Console.WriteLine(" Dog"); }
    }

        class BaseClass<T> where T : Animal
        {
            public void Eating(T obj)
            {
                obj.Eat();
            }
        }
   
}
