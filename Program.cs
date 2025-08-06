using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace learn1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a number:");
            int n = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter the number of terms:");
            int t = Convert.ToInt32(Console.ReadLine());

            int ans = 0;
            int sum = 0;

            for (int i = 1;i<=t; i++)
            {
                ans = ans * 10 + n;
                sum += ans;
                if (i < t)
                {
                    Console.Write(ans + " + ");
                }
                else
                {
                    Console.Write(ans);
                }
            }

        }
    }
}
