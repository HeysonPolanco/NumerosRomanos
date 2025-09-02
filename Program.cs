using System;
using System.Collections.Generic;

class RomanToInteger
{
    public static int RomanToInt(string s)
    {
        Dictionary<char, int> romanValues = new Dictionary<char, int>
        {
            {'I', 1},
            {'V', 5},
            {'X', 10},
            {'L', 50},
            {'C', 100},
            {'D', 500},
            {'M', 1000}
        };

        int total = 0;
        int prevValue = 0;

        for (int i = s.Length - 1; i >= 0; i--)
        {
            int currentValue = romanValues[s[i]];
            if (currentValue < prevValue)
            {
                total -= currentValue;
            }
            else
            {
                total += currentValue;
            }
            prevValue = currentValue;
        }

        return total;

        static void Main(string[] args)
        {

            Console.WriteLine("Enter a Roman numeral:");
            string roman = Console.ReadLine().ToUpper();

            int result = RomanToInt(roman);
            Console.WriteLine($"The integer value of {roman} is {result}");

            {
                bool ContinueRunning = true;

                while (ContinueRunning)
                {
                    Console.WriteLine("Enter Roman Numeral: ");
                    String romanNumeral = Console.ReadLine().ToUpper();

                    int reseult = RomanToInteger.RomanToInt(romanNumeral);
                    Console.WriteLine($"The integer value of {romanNumeral} is {reseult}");

                    Console.WriteLine("Do you want to convert another numeral? (y/n): ");
                    string userInput = Console.ReadLine().ToLower();

                    if (userInput != "y")
                    {
                        ContinueRunning = false;
                    }
                }
                Console.WriteLine("See you later Alligator!");
            }
        }
    }
}
