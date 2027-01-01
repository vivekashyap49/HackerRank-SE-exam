# C# Last-Minute Revision

## 1. Basic syntax

```csharp
int n = int.Parse(Console.ReadLine());
int[] arr = Console.ReadLine().Split().Select(int.Parse).ToArray();
string text = Console.ReadLine();

for (int i = 0; i < arr.Length; i++)
    Console.WriteLine(arr[i]);
```

For the input example above, include `using System;` and `using System.Linq;`. Do not print prompts in an online judge unless the statement asks for them.

## 2. Array and string essentials

| Task | C# |
|---|---|
| Array length | `arr.Length` |
| List size | `list.Count` |
| String length | `text.Length` |
| Sort array | `Array.Sort(arr)` |
| Reverse array | `Array.Reverse(arr)` |
| Convert string to char array | `text.ToCharArray()` |
| Convert char array to string | `new string(chars)` |
| Add to List | `list.Add(value)` |
| Remove by index | `list.RemoveAt(index)` |

Array indexes start at 0. The last valid index is `Length - 1`.

## 3. Collections

| Collection | Use | Key methods |
|---|---|---|
| `List<T>` | Dynamic ordered collection | Add, Remove, RemoveAt, Sort |
| `Dictionary<K,V>` | Key-value lookup / frequency | TryGetValue, ContainsKey, Add |
| `HashSet<T>` | Unique values | Add, Contains |
| `Stack<T>` | Last In, First Out | Push, Pop, Peek |
| `Queue<T>` | First In, First Out | Enqueue, Dequeue, Peek |

Frequency-count template:

```csharp
Dictionary<int, int> frequency = new Dictionary<int, int>();

foreach (int value in arr)
{
    if (!frequency.ContainsKey(value))
        frequency[value] = 0;

    frequency[value]++;
}
```

Safer lookup template:

```csharp
if (frequency.TryGetValue(value, out int count))
    frequency[value] = count + 1;
else
    frequency[value] = 1;
```

## 4. Must-know patterns

### Two pointers
Use two indexes when working from both ends or scanning a sorted array.

### Sliding window
Maintain a current range and update it by adding the new element and removing the outgoing element.

### Prefix sum
Maintain cumulative sums. For subarray-sum counting, store how often each prefix sum has appeared.

### Binary search
Use only on sorted data. Time complexity is O(log n).

### Hashing
Dictionary and HashSet provide O(1) average lookup and are useful for Two Sum, frequency counts and duplicate detection.

### Stack
Use a stack for balanced brackets and nested structures.

### Sorting
Comparison sorting is typically O(n log n). Check whether sorting is allowed because it changes original order.

## 5. Complexity quick table

| Operation | Typical complexity |
|---|---:|
| Array index access | O(1) |
| Linear search | O(n) |
| Binary search | O(log n) |
| Dictionary / HashSet lookup | O(1) average |
| Stack push / pop | O(1) |
| Queue enqueue / dequeue | O(1) |
| Efficient comparison sort | O(n log n) |
| Nested full-array loops | O(n²) |

## 6. Common mistakes
- Using `int` for a sum that may exceed its range; use `long`.
- Confusing `Length` with `Count`.
- Accessing index `arr[arr.Length]`, which is out of range.
- Forgetting duplicate values in second-largest or ranking questions.
- Using binary search on unsorted input.
- Returning a value when the method must return an index.
- Forgetting to handle an empty array.
- Printing extra text in an online judge.
- Changing the supplied method signature.
- Using LINQ without understanding whether it creates a new collection.

## 7. Method stub vs console input

If the platform provides:

```csharp
public static int Solve(int[] arr)
{
    // Write logic here
}
```

Write the method body and preserve its signature. Do not add another Main.

If the platform expects a complete console program, read from standard input and print only the requested output.
