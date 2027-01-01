# C# Problem-Solving Cheat Sheet

## Arrays and strings
- Array size: `arr.Length`
- String size: `text.Length`
- Access: `arr[i]`, `text[i]`
- Sort: `Array.Sort(arr)`
- Reverse: `Array.Reverse(arr)`
- Convert string to char array: `text.ToCharArray()`
- Convert char array to string: `new string(chars)`

## Collections
| Collection | Main use | Common methods |
|---|---|---|
| List<T> | Dynamic ordered values | Add, Remove, RemoveAt, Contains, Sort |
| Dictionary<K,V> | Key-value lookup and frequency | ContainsKey, TryGetValue, Add |
| HashSet<T> | Unique values and duplicate detection | Add, Contains, Remove |
| Stack<T> | LIFO | Push, Pop, Peek |
| Queue<T> | FIFO | Enqueue, Dequeue, Peek |

## LINQ
```csharp
numbers.Where(x => x > 5)
       .Select(x => x * 2)
       .OrderBy(x => x)
       .ToList();
```
- Where: filter.
- Select: transform.
- OrderBy / OrderByDescending: sort.
- GroupBy: group.
- Any: check whether any item matches.
- FirstOrDefault: first match or default.
- ToList: materialize the result.

## Useful patterns
- Two pointers: often O(n) on sorted arrays.
- Frequency dictionary: count occurrences in O(n) average time.
- HashSet: detect duplicates in O(n) average time.
- Binary search: O(log n), only on sorted data.
- Sliding window: O(n) for many fixed-size contiguous range problems.
- Prefix sum: O(n) preprocessing, O(1) range-sum query.

## Complexity reminders
| Operation | Typical time |
|---|---|
| Array index | O(1) |
| Linear search | O(n) |
| Binary search | O(log n) |
| Efficient comparison sort | O(n log n) |
| Bubble sort | O(n^2) |
| Dictionary / HashSet lookup | O(1) average |
| Stack push/pop | O(1) |
| Queue enqueue/dequeue | O(1) |

## Common exam mistakes
1. Using `int` for a sum that can overflow; use `long`.
2. Forgetting that array indexes start at 0.
3. Using binary search on an unsorted array.
4. Treating the second largest as the second array element after sorting; duplicates may matter.
5. Forgetting empty arrays and one-element arrays.
6. Updating a frequency dictionary before checking whether the key exists.
7. Sorting when the question requires preserving original order.
8. Printing prompts or explanations in an online judge.
9. Ignoring case sensitivity or tie-breaking rules.
10. Changing the method signature supplied by the platform.
