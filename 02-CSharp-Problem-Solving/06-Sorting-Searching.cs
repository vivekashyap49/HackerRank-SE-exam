using System;

class Program
{
    static void BubbleSort(int[] arr)
    {
        for (int i = 0; i < arr.Length - 1; i++)
        {
            bool swapped = false;

            for (int j = 0; j < arr.Length - 1 - i; j++)
            {
                if (arr[j] > arr[j + 1])
                {
                    int temp = arr[j];
                    arr[j] = arr[j + 1];
                    arr[j + 1] = temp;
                    swapped = true;
                }
            }

            if (!swapped)
                break;
        }
    }

    static int BinarySearch(int[] arr, int target)
    {
        int left = 0;
        int right = arr.Length - 1;

        while (left <= right)
        {
            int mid = left + (right - left) / 2;

            if (arr[mid] == target)
                return mid;

            if (arr[mid] < target)
                left = mid + 1;
            else
                right = mid - 1;
        }

        return -1;
    }

    static void Main()
    {
        int[] arr = { 5, 2, 8, 1, 3 };

        BubbleSort(arr);
        Console.WriteLine(string.Join(" ", arr));

        Console.WriteLine(BinarySearch(arr, 5));
        Console.WriteLine(BinarySearch(arr, 9));
    }
}

// Binary search works only on a sorted array.
// Bubble sort: O(n^2) time.
// Binary search: O(log n) time.
