# Mock 01 — Solutions

## Section A — Count subarrays with target sum

Use prefix sums and a frequency dictionary. For each current prefix sum, count earlier prefixes equal to current - target.

```csharp
static long CountSubarrays(int[] arr, long target)
{
    Dictionary<long, long> frequency = new Dictionary<long, long>();
    frequency[0] = 1;

    long prefixSum = 0;
    long answer = 0;

    foreach (int value in arr)
    {
        prefixSum += value;
        long required = prefixSum - target;

        if (frequency.ContainsKey(required))
            answer += frequency[required];

        if (!frequency.ContainsKey(prefixSum))
            frequency[prefixSum] = 0;

        frequency[prefixSum]++;
    }

    return answer;
}
```

Time: O(n) average. Space: O(n). The prefix sum and answer use long to avoid overflow.

## Section B — Paginated products

```csharp
using System;
using System.Text.Json;

static (int Count, long Total) Analyze(
    Func<int, string> fetchPage, string category, int minPrice)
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

            foreach (JsonElement item in root.GetProperty("data").EnumerateArray())
            {
                string itemCategory = item.GetProperty("category").GetString();
                bool active = item.GetProperty("active").GetBoolean();
                int price = item.GetProperty("price").GetInt32();

                if (itemCategory == category && active && price >= minPrice)
                {
                    count++;
                    total += price;
                }
            }
        }
    }

    return (count, total);
}
```

Expected: Count = 3; Total = 370.

## Section C — SQL

### 1. Departments with average salary greater than 65000
```sql
SELECT d.dept_name, AVG(e.salary) AS average_salary
FROM Department d
JOIN Employee e ON e.dept_id = d.dept_id
GROUP BY d.dept_id, d.dept_name
HAVING AVG(e.salary) > 65000;
```
Expected departments: Engineering (80000) and Finance (70000).

### 2. Second highest distinct salary
```sql
SELECT MAX(salary) AS second_highest_salary
FROM Employee
WHERE salary < (SELECT MAX(salary) FROM Employee);
```
Expected: 80000.

### 3. Every customer and total order amount
```sql
SELECT c.customer_id, c.customer_name,
       COALESCE(SUM(o.amount), 0) AS total_order_amount
FROM Customer c
LEFT JOIN Orders o ON o.customer_id = c.customer_id
GROUP BY c.customer_id, c.customer_name
ORDER BY c.customer_id;
```
Expected totals: Amit 2000, Pooja 5500, Rahul 1500, Sana 900, Karan 0.

## Common mistakes
- Using a nested O(n²) loop for subarray sums.
- Forgetting to fetch page 2.
- Using INNER JOIN in question 3, which would remove customers without orders.
