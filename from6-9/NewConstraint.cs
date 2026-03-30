using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.from6_10
{
    internal class NewConstraint<T> where T : new()
    {
        //Q9: What is the 'new()' constraint? Write an example.
        //	'new()':T must have parameterless constructor and allow creating instances of T inside the generic code
        public T CreateObject()
        {
            return new T(); //
        }

    }
    public class Employee
    { 
        public int Id;

        public Employee() { } 
    }
}
