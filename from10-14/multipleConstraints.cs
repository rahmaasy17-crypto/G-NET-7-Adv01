using ConsoleApp1.from11_15;
using ConsoleApp1.from16_20;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.from10_15
{
    internal class multipleConstraints<T> where T : Animal, IPrint, new()
    {
        //Q12: How do you apply multiple constraints? Write an example.
        //We do that by Apply more than one constraint.
        public void Data(T obj)
        {
            obj.Print();
        }

    }
}
