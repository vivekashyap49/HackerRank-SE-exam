using System;
using System.Collections.Generic;

class Program
{
    static Dictionary<int, int> CountFrequency(int[] arr)
    {
        Dictionary<int, int> frequency = new Dictionary<int, int>();

        foreach (int value in arr)
        {
            if (frequency.ContainsKey(value))
                frequency[value]++;
            else
                frequency[value] = 1;
        }

        return frequency;
    }

    static bool ContainsDuplicate(int[] arr)
    {
        HashSet<int> seen = new HashSet<int>();

        foreach (int value in arr)
        {
            if (!seen.Add(value))
                return true;
        }

        return false;
    }

    static List<int> RemoveDuplicates(int[] arr)
    {
        HashSet<int> seen = new HashSet<int>();
        List<int> result = new List<int>();

        foreach (int value in arr)
        {
            if (seen.Add(value))
                result.Add(value);
        }

        return result;
    }

    static void Main()
    {
        int[] arr = { 2, 3, 2, 5, 3, 2 };

        Dictionary<int, int> frequency = CountFrequency(arr);

        foreach (KeyValuePair<int, int> item in frequency)
        {
            Console.WriteLine(item.Key + " : " + item.Value);
        }

        Console.WriteLine(ContainsDuplicate(arr));
        Console.WriteLine(string.Join(" ", RemoveDuplicates(arr)));
    }
}

// Dictionary stores key-value pairs.
// HashSet stores unique values.
// HashSet.Add(value) returns false if the value already exists.
