using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static long SumArray(int[] arr)
    {
        long sum = 0;
        foreach (int value in arr)
            sum += value;
        return sum;
    }

    static int? SecondLargestDistinct(int[] arr)
    {
        int? largest = null;
        int? second = null;

        foreach (int value in arr)
        {
            if (!largest.HasValue || value > largest.Value)
            {
                second = largest;
                largest = value;
            }
            else if (value != largest.Value &&
                     (!second.HasValue || value > second.Value))
            {
                second = value;
            }
        }

        return second;
    }

    static bool IsPalindrome(string text)
    {
        int left = 0;
        int right = text.Length - 1;

        while (left < right)
        {
            if (char.ToLowerInvariant(text[left]) !=
                char.ToLowerInvariant(text[right]))
                return false;

            left++;
            right--;
        }

        return true;
    }

    static int CountVowels(string text)
    {
        int count = 0;

        foreach (char ch in text)
        {
            char c = char.ToLowerInvariant(ch);

            if ("aeiou".IndexOf(c) >= 0)
                count++;
        }

        return count;
    }

    static char? FirstNonRepeatingCharacter(string text)
    {
        Dictionary<char, int> frequency = new Dictionary<char, int>();

        foreach (char ch in text)
        {
            if (!frequency.ContainsKey(ch))
                frequency[ch] = 0;
            frequency[ch]++;
        }

        foreach (char ch in text)
        {
            if (frequency[ch] == 1)
                return ch;
        }

        return null;
    }

    static List<int> RemoveDuplicatesPreserveOrder(int[] arr)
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

    static bool HasPairWithSumSorted(int[] arr, int target)
    {
        int left = 0;
        int right = arr.Length - 1;

        while (left < right)
        {
            long sum = (long)arr[left] + arr[right];

            if (sum == target)
                return true;
            if (sum < target)
                left++;
            else
                right--;
        }

        return false;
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

    static bool AreBracketsBalanced(string text)
    {
        Stack<char> stack = new Stack<char>();

        foreach (char ch in text)
        {
            if (ch == '(' || ch == '{' || ch == '[')
                stack.Push(ch);
            else if (ch == ')' || ch == '}' || ch == ']')
            {
                if (stack.Count == 0)
                    return false;

                char top = stack.Pop();

                if (ch == ')' && top != '(')
                    return false;
                if (ch == '}' && top != '{')
                    return false;
                if (ch == ']' && top != '[')
                    return false;
            }
        }

        return stack.Count == 0;
    }

    static long MaximumSubarraySum(int[] arr, int k)
    {
        if (k <= 0 || k > arr.Length)
            throw new ArgumentException("Invalid window size.");

        long current = 0;

        for (int i = 0; i < k; i++)
            current += arr[i];

        long maximum = current;

        for (int i = k; i < arr.Length; i++)
        {
            current += arr[i];
            current -= arr[i - k];

            if (current > maximum)
                maximum = current;
        }

        return maximum;
    }

    static void Reverse(int[] arr, int left, int right)
    {
        while (left < right)
        {
            int temp = arr[left];
            arr[left] = arr[right];
            arr[right] = temp;
            left++;
            right--;
        }
    }

    static void RotateRight(int[] arr, int k)
    {
        if (arr.Length == 0)
            return;

        k %= arr.Length;

        Reverse(arr, 0, arr.Length - 1);
        Reverse(arr, 0, k - 1);
        Reverse(arr, k, arr.Length - 1);
    }

    static int[] MergeSortedArrays(int[] first, int[] second)
    {
        int[] result = new int[first.Length + second.Length];
        int i = 0;
        int j = 0;
        int k = 0;

        while (i < first.Length && j < second.Length)
        {
            if (first[i] <= second[j])
                result[k++] = first[i++];
            else
                result[k++] = second[j++];
        }

        while (i < first.Length)
            result[k++] = first[i++];

        while (j < second.Length)
            result[k++] = second[j++];

        return result;
    }

    static void Check(bool condition, string name)
    {
        if (!condition)
            throw new Exception("Failed: " + name);

        Console.WriteLine("PASS: " + name);
    }

    static void Main()
    {
        Check(SumArray(new int[] { 1, 2, 3, 4 }) == 10, "Q1 sum");
        Check(SumArray(new int[] { int.MaxValue, int.MaxValue }) == 4294967294L, "Q1 large sum");

        Check(SecondLargestDistinct(new int[] { 10, 5, 10, 8 }) == 8, "Q2 second largest");
        Check(SecondLargestDistinct(new int[] { 7, 7 }) == null, "Q2 no second value");
        Check(SecondLargestDistinct(new int[] { -5, -2, -9 }) == -5, "Q2 negative values");

        Check(IsPalindrome("Level"), "Q3 palindrome");
        Check(!IsPalindrome("hello"), "Q3 not palindrome");

        Check(CountVowels("Education") == 5, "Q4 vowels");

        Check(FirstNonRepeatingCharacter("swiss") == 'w', "Q5 first unique");
        Check(FirstNonRepeatingCharacter("aabb") == null, "Q5 no unique");

        Check(string.Join(",", RemoveDuplicatesPreserveOrder(new int[] { 4, 2, 4, 1, 2 })) == "4,2,1", "Q6 duplicates");

        Check(HasPairWithSumSorted(new int[] { 1, 2, 4, 6, 8 }, 10), "Q7 pair exists");
        Check(!HasPairWithSumSorted(new int[] { 1, 2, 4, 6, 8 }, 20), "Q7 pair absent");

        Check(BinarySearch(new int[] { 1, 3, 5, 7, 9 }, 7) == 3, "Q8 found");
        Check(BinarySearch(new int[] { 1, 3, 5, 7, 9 }, 4) == -1, "Q8 absent");

        Check(AreBracketsBalanced("({[]})"), "Q9 balanced");
        Check(!AreBracketsBalanced("([)]"), "Q9 incorrect nesting");

        Check(MaximumSubarraySum(new int[] { 2, 1, 5, 1, 3, 2 }, 3) == 9, "Q10 sliding window");
        Check(MaximumSubarraySum(new int[] { -5, -2, -8 }, 2) == -7, "Q10 negative values");

        int[] rotated = { 1, 2, 3, 4, 5 };
        RotateRight(rotated, 2);
        Check(rotated.SequenceEqual(new int[] { 4, 5, 1, 2, 3 }), "Q11 rotate");
        RotateRight(rotated, 7);
        Check(rotated.SequenceEqual(new int[] { 1, 2, 3, 4, 5 }), "Q11 larger rotation");

        Check(MergeSortedArrays(new int[] { 1, 3, 5 }, new int[] { 2, 4, 6 })
            .SequenceEqual(new int[] { 1, 2, 3, 4, 5, 6 }), "Q12 merge");
        Check(MergeSortedArrays(new int[0], new int[] { 1, 2 })
            .SequenceEqual(new int[] { 1, 2 }), "Q12 empty array");

        Console.WriteLine("All practice checks passed.");
    }
}

// This file contains original practice solutions and a local test harness.
// In HackerRank, submit only the required method/class and keep the given signature.
