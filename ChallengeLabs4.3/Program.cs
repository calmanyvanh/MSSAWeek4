/*
Write a function that reverses a string. The input string is given as an array of characters s.

You must do this by modifying the input array in-place. (Problem 344 in leetcode)

Example 1:

Input: s = ["h","e","l","l","o"]

Output: ["o","l","l","e","h"]

Example 2:

Input: s = ["H","a","n","n","a","h"]

Output: ["h","a","n","n","a","H"]
*/

using System;

class Program
{
    static void Main(string[] args)
    {
        char[] s1 = { 'h', 'e', 'l', 'l', 'o' };
        ReverseString(s1);
        Console.WriteLine(string.Join(",", s1)); // Output: o,l,l,e,h
        char[] s2 = { 'H', 'a', 'n', 'n', 'a', 'h' };
        ReverseString(s2);
        Console.WriteLine(string.Join(",", s2)); // Output: h,a,n,n,a,H
    }
    public static void ReverseString(char[] s)
    {
        int left = 0;
        int right = s.Length - 1;
        while (left < right)
        {
            // Swap characters
            char temp = s[left];
            s[left] = s[right];
            s[right] = temp;
            left++;
            right--;
        }
    }
}