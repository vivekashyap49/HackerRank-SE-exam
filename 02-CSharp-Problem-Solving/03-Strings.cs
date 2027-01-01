using System;
using System.Collections.Generic;

class Program
{
    static string ReverseString(string text)
    {
        char[] chars = text.ToCharArray();
        Array.Reverse(chars);
        return new string(chars);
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

            if (c == 'a' || c == 'e' || c == 'i' ||
                c == 'o' || c == 'u')
                count++;
        }

        return count;
    }

    static bool AreAnagrams(string first, string second)
    {
        Dictionary<char, int> frequency = new Dictionary<char, int>();

        foreach (char ch in first)
        {
            if (char.IsWhiteSpace(ch))
                continue;

            char c = char.ToLowerInvariant(ch);

            if (!frequency.ContainsKey(c))
                frequency[c] = 0;

            frequency[c]++;
        }

        foreach (char ch in second)
        {
            if (char.IsWhiteSpace(ch))
                continue;

            char c = char.ToLowerInvariant(ch);

            if (!frequency.ContainsKey(c))
                return false;

            frequency[c]--;

            if (frequency[c] < 0)
                return false;
        }

        foreach (int count in frequency.Values)
        {
            if (count != 0)
                return false;
        }

        return true;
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

    static void Main()
    {
        Console.WriteLine(ReverseString("hello"));
        Console.WriteLine(IsPalindrome("Level"));
        Console.WriteLine(CountVowels("Education"));
        Console.WriteLine(AreAnagrams("Listen", "Silent"));

        char? result = FirstNonRepeatingCharacter("swiss");
        Console.WriteLine(result.HasValue ? result.Value.ToString() : "Not found");
    }
}

// Output:
// olleh
// True
// 5
// True
// w
//
// Palindrome ignores letter case but checks every character.
// Anagram ignores letter case and whitespace, not punctuation.
