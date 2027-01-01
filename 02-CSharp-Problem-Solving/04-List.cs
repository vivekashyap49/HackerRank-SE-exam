using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<int> numbers = new List<int>();

        numbers.Add(10);
        numbers.Add(20);
        numbers.Add(30);

        numbers.Remove(20);

        Console.WriteLine("Count: " + numbers.Count);
        Console.WriteLine("Contains 10: " + numbers.Contains(10));

        numbers.Add(40);

        foreach (int value in numbers)
        {
            Console.WriteLine(value);
        }

        numbers.Sort();

        Console.WriteLine("After sorting:");
        Console.WriteLine(string.Join(" ", numbers));

        numbers.RemoveAt(0);

        Console.WriteLine("After removing first element:");
        Console.WriteLine(string.Join(" ", numbers));
    }
}

// Array uses Length.
// List<T> uses Count.
// List is dynamic: Add, Remove, RemoveAt and Contains are commonly used.
