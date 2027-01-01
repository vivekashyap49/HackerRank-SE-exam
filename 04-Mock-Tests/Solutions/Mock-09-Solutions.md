# Mock 09 — Solutions

## Section A — Two Sum

```csharp
using System.Collections.Generic;

static int[] TwoSum(int[] arr, int target)
{
    Dictionary<int, int> seen = new Dictionary<int, int>();

    for (int i = 0; i < arr.Length; i++)
    {
        int required = target - arr[i];

        if (seen.ContainsKey(required))
            return new int[] { seen[required], i };

        if (!seen.ContainsKey(arr[i]))
            seen[arr[i]] = i;
    }

    return new int[] { -1, -1 };
}
```

Time: O(n) average. Space: O(n). Store the first index of each value so the returned pair follows the left-to-right scan.

## Section B — Paginated deliveries

```csharp
using System;
using System.Text.Json;

static (int Count, long TotalAmount) AnalyzeDeliveries(
    Func<int, string> fetchPage)
{
    int count = 0;
    long totalAmount = 0;
    int totalPages = 1;

    for (int page = 1; page <= totalPages; page++)
    {
        using (JsonDocument doc = JsonDocument.Parse(fetchPage(page)))
        {
            JsonElement root = doc.RootElement;
            totalPages = root.GetProperty("total_pages").GetInt32();

            foreach (JsonElement delivery in root.GetProperty("data").EnumerateArray())
            {
                string status = delivery.GetProperty("status").GetString();
                int amount = delivery.GetProperty("amount").GetInt32();

                if (status == "DELIVERED" && amount >= 1000)
                {
                    count++;
                    totalAmount += amount;
                }
            }
        }
    }

    return (count, totalAmount);
}
```

Expected: Count = 3; TotalAmount = 3700.

## Section C — SQL

### 1. Departments above the company average salary
```sql
SELECT d.dept_name, AVG(e.salary) AS average_salary
FROM Department d
JOIN Employee e ON e.dept_id = d.dept_id
GROUP BY d.dept_id, d.dept_name
HAVING AVG(e.salary) > (SELECT AVG(salary) FROM Employee)
ORDER BY average_salary DESC;
```
The company average is 68000. Expected: Engineering = 80000; Finance = 70000.

### 2. Customers spending above the average customer total
```sql
WITH customer_totals AS
(
    SELECT c.customer_id, c.customer_name,
           COALESCE(SUM(o.amount), 0) AS total_spent
    FROM Customer c
    LEFT JOIN Orders o ON o.customer_id = c.customer_id
    GROUP BY c.customer_id, c.customer_name
)
SELECT customer_name, total_spent
FROM customer_totals
WHERE total_spent > (SELECT AVG(total_spent) FROM customer_totals)
ORDER BY total_spent DESC;
```
The average total spend across all five customers, including Karan's zero, is 1980. Expected: Pooja = 5500; Amit = 2000.

### 3. Earliest-hired employee in each department
```sql
WITH ranked AS
(
    SELECT e.emp_name, e.dept_id, e.hire_date,
           ROW_NUMBER() OVER
           (
               PARTITION BY e.dept_id
               ORDER BY e.hire_date, e.emp_id
           ) AS row_num
    FROM Employee e
)
SELECT r.emp_name, d.dept_name, r.hire_date
FROM ranked r
JOIN Department d ON d.dept_id = r.dept_id
WHERE r.row_num = 1
ORDER BY d.dept_id;
```
Expected: Aarav (Engineering), Diya (HR), Sara (Sales), Neha (Finance).

## Common mistakes
- Checking the dictionary after inserting the current element, which could reuse one array index.
- Forgetting to include zero-order customers when calculating the average customer spend.
- Using RANK when exactly one earliest employee per department is required; ROW_NUMBER with a tie-breaker is suitable.
