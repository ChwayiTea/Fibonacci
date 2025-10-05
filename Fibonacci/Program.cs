// See https://aka.ms/new-console-template for more information
using System;
namespace Fibonacci
{
    class Program
    {
        static void Main(string[] args)
        {
            int i, n, j, k;
            Console.Write("Enter a Number : ");
            n = Convert.ToInt32(Console.ReadLine());
            i = 0;
            j = 1;
            Console.Write($"{i} {j}");
           
            k = i + j;
            while (k <= n)
            {
                Console.Write($" {k}");
                
                i = j; //assign i to j as the next number
                j = k; //assign j to k as the next number
                k = i + j; //assign k to i + j as the next number
            }

            Console.ReadKey();
        }
    }
}