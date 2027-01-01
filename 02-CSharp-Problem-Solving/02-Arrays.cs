using System;

class Program
{
    static long SumArray(int[] arr)
    {
        long sum = 0;

        foreach (int value in arr)
            sum += value;

        return sum;
    }

    static int FindMaximum(int[] arr)
    {
        if (arr.Length == 0)
            throw new ArgumentException("Array cannot be empty.");

        int maximum = arr[0];

        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i] > maximum)
                maximum = arr[i];
        }

        return maximum;
    }

    static void ReverseArray(int[] arr)
    {
        int left = 0;
        int right = arr.Length - 1;

        while (left < right)
        {
            int temp = arr[left];
            arr[left] = arr[right];
            arr[right] = temp;

            left++;
            right--;
        }
    }

    static int? SecondLargestDistinct(int[] arr)
    {
        int? largest = null;
        int? secondLargest = null;

        foreach (int value in arr)
        {
            if (!largest.HasValue || value > largest.Value)
            {
                secondLargest = largest;
                largest = value;
            }
            else if (value != largest.Value &&
                     (!secondLargest.HasValue || value > secondLargest.Value))
            {
                secondLargest = value;
            }
        }

        return secondLargest;
    }

    static int LinearSearch(int[] arr, int target)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] == target)
                return i;
        }

        return -1;
    }

    static void Main()
    {
        int[] arr = { 10, 5, 20, 8, 20 };

        Console.WriteLine(SumArray(arr));
        Console.WriteLine(FindMaximum(arr));

        int? second = SecondLargestDistinct(arr);
        Console.WriteLine(second.HasValue ? second.Value.ToString() : "Not found");

        Console.WriteLine(LinearSearch(arr, 8));

        ReverseArray(arr);
        Console.WriteLine(string.Join(" ", arr));
    }
}

// Output:
// 63
// 20
// 10
// 3
// 20 8 20 5 10
