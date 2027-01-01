# Mock 02 — Solutions

## Section A — First non-repeating character

```csharp
static char? FirstUnique(string text)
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
```

Time: O(n) average. Space: O(k), where k is the number of distinct characters.

## Section B — Paginated paid orders

```csharp
using System;
using System.Text.Json;

static (int Count, long Total) AnalyzePaidOrders(
    Func<int, string> fetchPage)
{
    int count = 0;
    long total = 0;
    int totalPages = 1;

    for (int page = 1; page <= totalPages; page++)
    {
        using (JsonDocument doc = JsonDocument.Parse(fetchPage(page)))
        {
            JsonElement root = doc.RootElement;
            totalPages = root.GetProperty("total_pages").GetInt32();

            foreach (JsonElement order in root.GetProperty("data").EnumerateArray())
            {
                if (order.GetProperty("status").GetString() == "PAID")
                {
                    count++;
                    total += order.GetProperty("amount").GetInt32();
                }
            }
        }
    }

    return (count, total);
}
```

Expected: Count = 4; Total = 4300.

## Section C — SQL

### 1. Customers with no orders
```sql
SELECT c.customer_id, c.customer_name
FROM Customer c
WHERE NOT EXISTS
(
    SELECT 1
    FROM Orders o
    WHERE o.customer_id = c.customer_id
);
```
Expected: Karan.

### 2. Highest-paid employee(s) in each department
```sql
WITH ranked AS
(
    SELECT e.emp_name, e.dept_id, e.salary,
           DENSE_RANK() OVER
           (
               PARTITION BY e.dept_id
               ORDER BY e.salary DESC
           ) AS rnk
    FROM Employee e
)
SELECT emp_name, dept_id, salary
FROM ranked
WHERE rnk = 1
ORDER BY dept_id, emp_name;
```
Expected: Aarav (Engineering), Diya (HR), Sara (Sales), Neha and Ishan (Finance).

### 3. Monthly sales in 2024
```sql
SELECT DATE_FORMAT(order_date, '%Y-%m') AS month,
       SUM(amount) AS total_sales
FROM Orders
WHERE order_date >= '2024-01-01'
  AND order_date < '2025-01-01'
GROUP BY DATE_FORMAT(order_date, '%Y-%m')
ORDER BY month;
```
Expected: 2024-01 = 3700; 2024-02 = 2300; 2024-03 = 3900.

## Common mistakes
- Returning only one employee when there is a tie for top salary.
- Forgetting to partition ranking by department.
- Grouping monthly sales by month number only, which can mix different years.
