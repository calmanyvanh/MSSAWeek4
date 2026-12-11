/*
If number contains 3

Write a method that checks if given number (positive integer) contains digit 3. Do not convert number to other type. Do not use built-in functions like Contains(), StartsWith(), etc.

Expected input and output

IfNumberContains3(7201432) → true IfNumberContains3(87501) → false

*/

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine(IfNumberContains3(7201432)); // true
        Console.WriteLine(IfNumberContains3(87501));   // false
    }
    static bool IfNumberContains3(int number)
    {
        while (number > 0)
        {
            int digit = number % 10; // Get the last digit
            if (digit == 3)
            {
                return true; // Found a 3
            }
            number /= 10; // Remove the last digit
        }
        return false; // No 3 found
    }
}