using System;
using System.Collections.Generic;
using System.Text;

namespace Palindrome_Checker
{
    internal class Program
    {
        internal static bool IsPalindrome(string str)
        {
            int left = 0;
            int right = str.Length - 1;
            while (left < right)
            {
                if (str[left] != str[right])
                {
                    return false;
                }
                left++;
                right--;
            }
            return true;
        }

        static void Main(String[] args)
        {
            Console.Write("Enter a string: ");
            string input = Console.ReadLine();
            if (IsPalindrome(input))
            {
                Console.WriteLine($"\"{input}\" is a palindrome.");
            }
            else
            {
                Console.WriteLine($"\"{input}\" is not a palindrome.");
            }
        }
    }
}