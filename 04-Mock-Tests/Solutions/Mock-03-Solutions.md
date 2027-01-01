# Mock 03 — Solutions

## Section A — Rotate array right

```csharp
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
```

Time: O(n). Extra space: O(1). Modulo handles k larger than the array length.

## Section B — Eligible users across pages

```csharp
using System;
using System.Collections.Generic;
using System.Text.Json;

static List<string> GetEligibleUsers(Func<int, string> fetchPage)
{
    List<string> names = new List<string>();
    int totalPages = 1;

    for (int page = 1; page <= totalPages; page++)
    {
        using (JsonDocument doc = JsonDocument.Parse(fetchPage(page)))
        {
            JsonElement root = doc.RootElement;
            totalPages = root.GetProperty("total_pages").GetInt32();

            foreach (JsonElement user in root.GetProperty("data").EnumerateArray())
            {
                int age = user.GetProperty("age").GetInt32();
                bool completed = user.GetProperty("completed").GetBoolean();

                if (age >= 18 && completed)
                    names.Add(user.GetProperty("name").GetString());
            }
        }
    }

    names.Sort(StringComparer.Ordinal);
    return names;
}
```

Expected: Ana, Dan, Eva.

## Section C — SQL

### 1. Employees above their department average
```sql
SELECT e.emp_name, e.dept_id, e.salary
FROM Employee e
WHERE e.salary >
(
    SELECT AVG(e2.salary)
    FROM Employee e2
    WHERE e2.dept_id = e.dept_id
)
ORDER BY e.dept_id, e.emp_name;
```
Expected: Aarav (Engineering), Diya (HR), Sara (Sales). Finance has no employee strictly above its department average.

### 2. Department counts including zero
```sql
SELECT d.dept_name, COUNT(e.emp_id) AS employee_count
FROM Department d
LEFT JOIN Employee e ON e.dept_id = d.dept_id
GROUP BY d.dept_id, d.dept_name
ORDER BY d.dept_id;
```
Expected: Engineering 3, HR 2, Sales 3, Finance 2, Legal 0.

### 3. Duplicate salary values
```sql
SELECT salary, COUNT(*) AS occurrences
FROM Employee
GROUP BY salary
HAVING COUNT(*) > 1
ORDER BY salary DESC;
```
Expected duplicates: 75000 (2), 70000 (2), 55000 (2).

## Common mistakes
- Reversing the wrong ranges in the rotation algorithm.
- Sorting names before collecting all pages.
- Using COUNT(*) after a LEFT JOIN when you need a zero count for unmatched departments; count the child primary key instead.
