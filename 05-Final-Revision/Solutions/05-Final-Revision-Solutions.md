# Final Revision Test — Solutions

Open only after attempting all questions.

## Section A — C# Problem Solving

### Question 1 — Second largest distinct element

```csharp
static int? SecondLargestDistinct(int[] arr)
{
    int? largest = null;
    int? secondLargest = null;

    foreach (int value in arr)
    {
        if (largest == null || value > largest.Value)
        {
            secondLargest = largest;
            largest = value;
        }
        else if (value != largest.Value &&
                 (secondLargest == null || value > secondLargest.Value))
        {
            secondLargest = value;
        }
    }

    return secondLargest;
}
```

Time: O(n). Extra space: O(1). The duplicate check ensures that repeated copies of the largest value do not become the second largest.

### Question 2 — Remove duplicates and preserve order

```csharp
using System.Collections.Generic;

static List<int> RemoveDuplicates(int[] arr)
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
```

Time: O(n) average. Extra space: O(n). HashSet.Add returns true only when the value was not already present.

## Section B — REST API / JSON

### Question 3 — Filter paginated products

```csharp
using System;
using System.Text.Json;

static (int Count, long TotalPrice) AnalyzeProducts(
    Func<int, string> fetchPage, int minPrice)
{
    int count = 0;
    long totalPrice = 0;
    int totalPages = 1;

    for (int page = 1; page <= totalPages; page++)
    {
        using (JsonDocument doc = JsonDocument.Parse(fetchPage(page)))
        {
            JsonElement root = doc.RootElement;
            totalPages = root.GetProperty("total_pages").GetInt32();

            foreach (JsonElement product in root.GetProperty("data").EnumerateArray())
            {
                string category = product.GetProperty("category").GetString();
                int price = product.GetProperty("price").GetInt32();
                bool available = product.GetProperty("available").GetBoolean();

                if (category == "Electronics" &&
                    available &&
                    price >= minPrice)
                {
                    count++;
                    totalPrice += price;
                }
            }
        }
    }

    return (count, totalPrice);
}
```

Expected: Count = 3; TotalPrice = 3700.

Why:
- Page 1 matches: 1200.
- Page 2 matches: 1500 and 1000.
- The 800 product is below the minimum, Books is the wrong category, and the unavailable product must be excluded.

## Section C — SQL

### Question 4 — Employees above their department average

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

Expected: Aarav, Diya and Sara.

### Question 5 — Department employee count including empty departments

```sql
SELECT d.dept_name, COUNT(e.emp_id) AS employee_count
FROM Department d
LEFT JOIN Employee e ON e.dept_id = d.dept_id
GROUP BY d.dept_id, d.dept_name
ORDER BY d.dept_id;
```

Expected: Engineering 3, HR 2, Sales 3, Finance 2, Legal 0.

Why COUNT(e.emp_id)? A LEFT JOIN creates a row with NULL employee columns for an empty department. COUNT(e.emp_id) ignores that NULL and returns zero.

### Question 6 — Second highest distinct salary

```sql
SELECT MAX(salary) AS second_highest_salary
FROM Employee
WHERE salary < (SELECT MAX(salary) FROM Employee);
```

Expected: 80000.

Why MAX below the maximum? It returns the next distinct salary even if the highest salary occurs more than once.
