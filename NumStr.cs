using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace learn1
{
    internal class NumStr
    {
        public static void Main(string[] args)
        {
            for (int i=4; i >= 1; i--)
            {
                for (int j =i; j >= 1; j--)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
       
        }

    }
}
