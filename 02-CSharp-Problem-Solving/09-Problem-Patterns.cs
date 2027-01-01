using System;

class Program
{
    static bool HasPairWithSum(int[] sortedArr, int target)
    {
        int left = 0;
        int right = sortedArr.Length - 1;

        while (left < right)
        {
            long sum = (long)sortedArr[left] + sortedArr[right];

            if (sum == target)
                return true;

            if (sum < target)
                left++;
            else
                right--;
        }

        return false;
    }

    static long[] BuildPrefixSum(int[] arr)
    {
        long[] prefix = new long[arr.Length + 1];

        for (int i = 0; i < arr.Length; i++)
        {
            prefix[i + 1] = prefix[i] + arr[i];
        }

        return prefix;
    }

    static long RangeSum(long[] prefix, int left, int right)
    {
        if (left < 0 || right >= prefix.Length - 1 || left > right)
            throw new ArgumentException("Invalid range.");

        return prefix[right + 1] - prefix[left];
    }

    static long MaximumWindowSum(int[] arr, int k)
    {
        if (k <= 0 || k > arr.Length)
            throw new ArgumentException("Invalid window size.");

        long currentSum = 0;

        for (int i = 0; i < k; i++)
            currentSum += arr[i];

        long maximumSum = currentSum;

        for (int i = k; i < arr.Length; i++)
        {
            currentSum += arr[i];
            currentSum -= arr[i - k];

            if (currentSum > maximumSum)
                maximumSum = currentSum;
        }

        return maximumSum;
    }

    static void Main()
    {
        int[] sorted = { 1, 2, 4, 6, 8 };
        Console.WriteLine(HasPairWithSum(sorted, 10));

        int[] arr = { 2, 1, 5, 1, 3, 2 };
        long[] prefix = BuildPrefixSum(arr);

        Console.WriteLine(RangeSum(prefix, 1, 3));
        Console.WriteLine(MaximumWindowSum(arr, 3));
    }
}

// Two pointers: useful on sorted arrays.
// Prefix sum: useful for repeated range-sum queries.
// Sliding window: useful for fixed-size contiguous subarrays.
