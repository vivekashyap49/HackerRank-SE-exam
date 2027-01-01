# Mock 06 — Solutions

## Section A — Move zeroes to the end

```csharp
static void MoveZeroes(int[] arr)
{
    int position = 0;

    foreach (int value in arr)
    {
        if (value != 0)
        {
            arr[position] = value;
            position++;
        }
    }

    while (position < arr.Length)
    {
        arr[position] = 0;
        position++;
    }
}
```

Time: O(n). Extra space: O(1). The first pass copies non-zero values in their original order; the second fills the remaining positions with zeroes.

## Section B — Inventory across all pages

```csharp
using System;
using System.Text.Json;

static (int Count, long TotalStock) AnalyzeInventory(
    Func<int, string> fetchPage, int minStock)
{
    int count = 0;
    long totalStock = 0;
    int totalPages = 1;

    for (int page = 1; page <= totalPages; page++)
    {
        using (JsonDocument doc = JsonDocument.Parse(fetchPage(page)))
        {
            JsonElement root = doc.RootElement;
            totalPages = root.GetProperty("total_pages").GetInt32();

            foreach (JsonElement product in root.GetProperty("data").EnumerateArray())
            {
                bool active = product.GetProperty("active").GetBoolean();
                int stock = product.GetProperty("stock").GetInt32();

                if (active && stock >= minStock)
                {
                    count++;
                    totalStock += stock;
                }
            }
        }
    }

    return (count, totalStock);
}
```

Expected for minStock = 10: Count = 2; TotalStock = 27.

## Section C — SQL

### 1. Maximum salary by department, including empty departments
```sql
SELECT d.dept_name, MAX(e.salary) AS maximum_salary
FROM Department d
LEFT JOIN Employee e ON e.dept_id = d.dept_id
GROUP BY d.dept_id, d.dept_name
ORDER BY d.dept_id;
```
Legal has NULL because it has no employees.

### 2. Employee count by salary band
```sql
SELECT
    CASE
        WHEN salary >= 80000 THEN 'High'
        WHEN salary >= 60000 THEN 'Medium'
        ELSE 'Entry'
    END AS salary_band,
    COUNT(*) AS employee_count
FROM Employee
GROUP BY salary_band
ORDER BY FIELD(salary_band, 'High', 'Medium', 'Entry');
```
Expected: High = 2, Medium = 5, Entry = 3.

### 3. Customers with at least two orders
```sql
SELECT c.customer_name, COUNT(o.order_id) AS order_count
FROM Customer c
JOIN Orders o ON o.customer_id = c.customer_id
GROUP BY c.customer_id, c.customer_name
HAVING COUNT(o.order_id) >= 2
ORDER BY c.customer_name;
```
Expected: Amit = 2; Pooja = 2.

## Common mistakes
- Sorting the array or using another array when the question asks for in-place modification.
- Forgetting the active flag in the REST API filter.
- Using COUNT(*) with a LEFT JOIN when counting child records; count the child table's primary key instead.
