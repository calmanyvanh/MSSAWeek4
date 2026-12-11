/*
Divisible by 2 or 3

Given two integers, write a method that returns their multiplication if they are both divisible by 2 or 3, otherwise returns their sum.

Expected input and output

DivisibleBy2or3(15, 30) → 450 DivisibleBy2or3(2, 90) → 180 DivisibleBy2or3(7, 12) → 19
*/

using System;   

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine(DivisibleBy2or3(15, 30)); // Output: 450
        Console.WriteLine(DivisibleBy2or3(2, 90));  // Output: 180
        Console.WriteLine(DivisibleBy2or3(7, 12));  // Output: 19
    }
    static int DivisibleBy2or3(int a, int b)
    {
        if ((a % 2 == 0 || a % 3 == 0) && (b % 2 == 0 || b % 3 == 0))
        {
            return a * b;
        }
        else
        {
            return a + b;
        }   
    }
}