using System;

class Program
{
    static void Main()
    {
        // Example input:
        // 5
        // 10 20 30 40 50

        string[] input = Console.In.ReadToEnd()
            .Split((char[])null, StringSplitOptions.RemoveEmptyEntries);

        int index = 0;

        int n = int.Parse(input[index]);

        int[] arr = new int[n];

        for (int i = 0; i < n; i++)
        {
            arr[i] = int.Parse(input[index + 1 + i]);
        }

        long sum = 0;

        for (int i = 0; i < n; i++)
        {
            sum += arr[i];
        }

        Console.WriteLine(sum);
    }
}

// Input:
// 5
// 10 20 30 40 50
// Output:
// 150
//
// Console.In.ReadToEnd() handles values separated by spaces or new lines.
// In a real HackerRank stub, use its given input method and signature.
