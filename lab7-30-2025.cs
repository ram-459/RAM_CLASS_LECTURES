using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace learn1
{
    internal class lab7_30_2025
    {
        //write a program to swap values of two variables using call by reference

        static void Swap(ref int a, ref int b)
        {
            //int temp = a;
            //a = b;
            //b = temp
            //;
            a = a + b;
            b = a - b;
            a = a - b;

        
        }
        public static void Main(string[] args)
        {
            int x = 10, y = 20;
            Console.WriteLine("Before Swap: x = " + x + ", y = " + y);
            Swap(ref x, ref y);
            Console.WriteLine("After Swap: x = " + x + ", y = " + y);
        }

    }
}
