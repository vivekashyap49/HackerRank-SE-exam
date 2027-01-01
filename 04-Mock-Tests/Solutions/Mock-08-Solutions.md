# Mock 08 — Solutions

## Section A — First occurrence using binary search

```csharp
static int FirstOccurrence(int[] arr, int target)
{
    int left = 0;
    int right = arr.Length - 1;
    int answer = -1;

    while (left <= right)
    {
        int mid = left + (right - left) / 2;

        if (arr[mid] == target)
        {
            answer = mid;
            right = mid - 1;
        }
        else if (arr[mid] < target)
        {
            left = mid + 1;
        }
        else
        {
            right = mid - 1;
        }
    }

    return answer;
}
```

Time: O(log n). Extra space: O(1). When the target is found, continue searching on the left side to find its first occurrence.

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
                bool active = user.GetProperty("active").GetBoolean();

                if (active && age >= 21)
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

### 1. Top two distinct salary levels in each department
```sql
WITH ranked AS
(
    SELECT e.emp_name, e.dept_id, e.salary,
           DENSE_RANK() OVER
           (
               PARTITION BY e.dept_id
               ORDER BY e.salary DESC
           ) AS salary_rank
    FROM Employee e
)
SELECT emp_name, dept_id, salary, salary_rank
FROM ranked
WHERE salary_rank <= 2
ORDER BY dept_id, salary_rank, emp_name;
```
Expected:
- Engineering: Aarav (90000), Meera and Kabir (75000).
- HR: Diya (60000), Rohan (50000).
- Sales: Sara (80000), Vivek and Zoya (55000).
- Finance: Neha and Ishan (70000).
- Legal: no employees.

### 2. Orders above the overall average order amount
```sql
SELECT order_id, amount
FROM Orders
WHERE amount > (SELECT AVG(amount) FROM Orders)
ORDER BY amount DESC;
```
Expected: order 1005 (3000) and order 1002 (2500). The average is 1650.

### 3. Order count for every customer
```sql
SELECT c.customer_name, COUNT(o.order_id) AS order_count
FROM Customer c
LEFT JOIN Orders o ON o.customer_id = c.customer_id
GROUP BY c.customer_id, c.customer_name
ORDER BY c.customer_id;
```
Expected: Amit 2, Pooja 2, Rahul 1, Sana 1, Karan 0.

## Common mistakes
- Returning immediately after finding a matching midpoint; duplicates may exist to its left.
- Sorting before collecting all API pages.
- Using RANK instead of DENSE_RANK when the question asks for distinct salary levels.
