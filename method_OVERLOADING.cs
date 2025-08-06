using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace learn1
{
    internal class method_OVERLOADING
    {
        static int Add(int x, int y)
        { return x + y; }

        static int Add(int x, int y , int z)
        { return x + y+ z; }

        static double Add(double x, double y)
        { return x + y; }

        static double Add(double x, double y, double z)
        { return x + y + z; }

        static void Main(string[] args)
        {
            Console.WriteLine("Sum of 2 integers: " + Add(10, 20));
            Console.WriteLine("Sum of 3 integers: " + Add(10, 20, 30));
            Console.WriteLine("Sum of 2 doubles: " + Add(10.5, 20.5));
            Console.WriteLine("Sum of 3 doubles: " + Add(10.5, 20.5, 30.5));
        }



    }
}
