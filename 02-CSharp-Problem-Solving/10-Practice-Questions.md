# 12 Original C# Problem-Solving Questions

Attempt each question without opening the solutions first. Unless stated otherwise, use the supplied method signature in the solution file only as a reference; on HackerRank, preserve the signature in the actual problem.

## Q1. Sum of array
Return the sum of all integers as a long.
Input: [1, 2, 3, 4]
Output: 10

## Q2. Second largest distinct element
Return the second largest distinct value. If it does not exist, return null.
Input: [10, 5, 10, 8]
Output: 8
Input: [7, 7]
Output: null

## Q3. Palindrome check
Check whether a string is a palindrome, ignoring letter case. Do not ignore spaces or punctuation.
Input: "Level"
Output: true

## Q4. Count vowels
Count a, e, i, o, u in a string, ignoring case.
Input: "Education"
Output: 5

## Q5. First non-repeating character
Return the first character that occurs exactly once, or null if none exists. This question is case-sensitive.
Input: "swiss"
Output: 'w'

## Q6. Remove duplicates
Return unique integers in the order of their first appearance.
Input: [4, 2, 4, 1, 2]
Output: [4, 2, 1]

## Q7. Pair with target sum
The input array is sorted. Return true if two different elements add to target.
Input: array [1, 2, 4, 6, 8], target 10
Output: true

## Q8. Binary search
Return the index of target in a sorted array, or -1 if absent. Any matching index is acceptable when duplicates exist.
Input: array [1, 3, 5, 7, 9], target 7
Output: 3

## Q9. Balanced brackets
Check whether (), {} and [] are correctly matched and nested. Ignore all non-bracket characters.
Input: "({[]})"
Output: true
Input: "([)]"
Output: false

## Q10. Maximum sum of a fixed-size subarray
Return the maximum sum of any contiguous subarray of exactly k elements. Use long for the sum.
Input: array [2, 1, 5, 1, 3, 2], k = 3
Output: 9

## Q11. Rotate array right
Rotate an array right by k positions in place. k is non-negative.
Input: array [1, 2, 3, 4, 5], k = 2
Output: [4, 5, 1, 2, 3]

## Q12. Merge two sorted arrays
Return a sorted array containing all elements from both sorted arrays.
Input: [1, 3, 5] and [2, 4, 6]
Output: [1, 2, 3, 4, 5, 6]

## Extra edge cases to try
- Empty array and one-element array.
- All values equal.
- Negative values and duplicate values.
- No matching element.
- Already sorted and reverse-sorted arrays.
- Very large sums that require long.
- k = 1 and k = array length for the sliding-window question.
- Rotation where k is larger than the array length.
