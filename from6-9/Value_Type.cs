using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.from6_10
{


    //Q7: What is the 'struct' constraint? Write an example.
    // struct mean that T must be value types only 


    internal class Value_Type<T> where T : struct
    {
        public string Concatmyvalue(T A, T B) => $"A= {A} AND B = {B}";
    }
}
