/*
Assignment4.3.2

Write a program in C# Sharp to count the frequency of each element of an array.
Test Data :
Input the number of elements to be stored in the array :3
Input 3 elements in the array :
element - 0 : 25
element - 1 : 12
element - 2 : 43
Expected Output :
Frequency of all elements of array :
25 occurs 1 times
12 occurs 1 times
43 occurs 1 times
*/

using System;

public class  Program
{
    static void Main()
    {
        Console.WriteLine("Input the number of elements to be stored in the array :");
        int n = Convert.ToInt32(Console.ReadLine());
        int[] arr = new int[n];

        Console.WriteLine($"Input {n} elements in the array:");
        for (int i = 0; i < n; i++)
        {
            Console.Write($"element - {i} : ");
            arr[i] = Convert.ToInt32(Console.ReadLine());
        }

        Console.WriteLine("Frequency of all elements of array :");
        
        List<int> seen = new List<int>();

        for (int i = 0; i < n; i++)
        {

            
            if (seen.Contains(arr[i]))
            {
                continue; // Skip if the element has already been counted
            }
            
            int count = 0;
            for (int j = 0; j < n; j++)
            {
                if (arr[i] == arr[j])
                {
                    count++;
                }
            }
            Console.WriteLine($"{arr[i]} occurs {count} times");

            seen.Add(arr[i]); // Add the element to the list of seen elements
        }
    }
}

