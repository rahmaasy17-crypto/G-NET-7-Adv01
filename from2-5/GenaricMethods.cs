using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlTypes;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.from2_5
{
    internal  static class GenaricMethods
    {
        // Q4: What is a generic method? Write Swap<T> method.
        // generic method has its own type parameters and It can exist in both generic and non-generic classes
        public static void Swap<T>(ref T x, ref T y) 
        {
            T z=x;
            x=y;    
            y=z;

        }
        //Q5: Write a generic method FindMax<T> that finds maximum value
        public static T FindMax<T>(T[] values) where T : IComparable<T> //INumber<T> //OR 
        {
            T max = values[0];
            foreach (var value in values) 
            {
                if (value.CompareTo(max) > 0) { max = value; }
            }return max;
         
    }
    }
}
