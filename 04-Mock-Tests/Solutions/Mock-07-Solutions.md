# Mock 07 — Solutions

## Section A — Longest substring without repeating characters

```csharp
using System.Collections.Generic;

static int LongestUniqueSubstring(string text)
{
    Dictionary<char, int> lastSeen = new Dictionary<char, int>();
    int left = 0;
    int maximumLength = 0;

    for (int right = 0; right < text.Length; right++)
    {
        char current = text[right];

        if (lastSeen.ContainsKey(current) && lastSeen[current] >= left)
            left = lastSeen[current] + 1;

        lastSeen[current] = right;

        int currentLength = right - left + 1;

        if (currentLength > maximumLength)
            maximumLength = currentLength;
    }

    return maximumLength;
}
```

Time: O(n) average. Space: O(k), where k is the number of distinct characters. The check against left prevents moving the window backwards.

## Section B — Paginated tickets

```csharp
using System;
using System.Text.Json;

static (int Count, long TotalPoints) AnalyzeTickets(
    Func<int, string> fetchPage)
{
    int count = 0;
    long totalPoints = 0;
    int totalPages = 1;

    for (int page = 1; page <= totalPages; page++)
    {
        using (JsonDocument doc = JsonDocument.Parse(fetchPage(page)))
        {
            JsonElement root = doc.RootElement;
            totalPages = root.GetProperty("total_pages").GetInt32();

            foreach (JsonElement ticket in root.GetProperty("data").EnumerateArray())
            {
                string status = ticket.GetProperty("status").GetString();
                int priority = ticket.GetProperty("priority").GetInt32();

                if (status == "OPEN" && priority >= 4)
                {
                    count++;
                    totalPoints += ticket.GetProperty("points").GetInt32();
                }
            }
        }
    }

    return (count, totalPoints);
}
```

Expected: Count = 3; TotalPoints = 17.

## Section C — SQL

### 1. Employees with duplicate salaries
```sql
SELECT e.emp_name, e.salary
FROM Employee e
WHERE EXISTS
(
    SELECT 1
    FROM Employee other
    WHERE other.salary = e.salary
      AND other.emp_id <> e.emp_id
)
ORDER BY e.salary DESC, e.emp_name;
```
Expected: Meera and Kabir (75000), Neha and Ishan (70000), Vivek and Zoya (55000).

### 2. Average order amount per customer, including customers with no orders
```sql
SELECT c.customer_name,
       COALESCE(AVG(o.amount), 0) AS average_order_amount
FROM Customer c
LEFT JOIN Orders o ON o.customer_id = c.customer_id
GROUP BY c.customer_id, c.customer_name
ORDER BY c.customer_id;
```
Expected: Amit 1000, Pooja 2750, Rahul 1500, Sana 900, Karan 0.

### 3. Departments with more than two employees
```sql
SELECT d.dept_name, COUNT(e.emp_id) AS employee_count
FROM Department d
JOIN Employee e ON e.dept_id = d.dept_id
GROUP BY d.dept_id, d.dept_name
HAVING COUNT(e.emp_id) > 2;
```
Expected: Engineering = 3; Sales = 3.

## Common mistakes
- Resetting the sliding-window left pointer when a repeated character is outside the current window.
- Filtering only by priority or only by status.
- Using WHERE with an aggregate instead of HAVING.
