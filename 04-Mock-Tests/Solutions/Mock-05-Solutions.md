# Mock 05 — Solutions

## Section A — Maximum sum of a fixed-size subarray

```csharp
static long MaximumWindowSum(int[] arr, int k)
{
    if (k <= 0 || k > arr.Length)
        throw new ArgumentException("Invalid window size.");

    long currentSum = 0;

    for (int i = 0; i < k; i++)
        currentSum += arr[i];

    long maximumSum = currentSum;

    for (int i = k; i < arr.Length; i++)
    {
        currentSum += arr[i];
        currentSum -= arr[i - k];

        if (currentSum > maximumSum)
            maximumSum = currentSum;
    }

    return maximumSum;
}
```

Time: O(n). Extra space: O(1). Initializing maximumSum from the first window correctly handles all-negative arrays.

## Section B — Paginated sales

```csharp
using System;
using System.Text.Json;

static (int Count, long Revenue) AnalyzeSales(
    Func<int, string> fetchPage)
{
    int count = 0;
    long revenue = 0;
    int totalPages = 1;

    for (int page = 1; page <= totalPages; page++)
    {
        using (JsonDocument doc = JsonDocument.Parse(fetchPage(page)))
        {
            JsonElement root = doc.RootElement;
            totalPages = root.GetProperty("total_pages").GetInt32();

            foreach (JsonElement item in root.GetProperty("data").EnumerateArray())
            {
                string category = item.GetProperty("category").GetString();
                string status = item.GetProperty("status").GetString();
                int amount = item.GetProperty("amount").GetInt32();

                if (category == "Grocery" &&
                    status == "DELIVERED" &&
                    amount >= 500)
                {
                    count++;
                    revenue += amount;
                }
            }
        }
    }

    return (count, revenue);
}
```

Expected: Count = 3; Revenue = 2000.

## Section C — SQL

### 1. Third highest distinct salary
```sql
WITH ranked AS
(
    SELECT salary,
           DENSE_RANK() OVER (ORDER BY salary DESC) AS rnk
    FROM Employee
)
SELECT MAX(salary) AS third_highest_salary
FROM ranked
WHERE rnk = 3;
```
Expected: 75000.

### 2. Rank employees within each department
```sql
SELECT emp_name, dept_id, salary,
       DENSE_RANK() OVER
       (
           PARTITION BY dept_id
           ORDER BY salary DESC
       ) AS salary_rank
FROM Employee
ORDER BY dept_id, salary_rank, emp_name;
```

### 3. Latest order for each customer
```sql
WITH ranked_orders AS
(
    SELECT order_id, customer_id, order_date, amount,
           ROW_NUMBER() OVER
           (
               PARTITION BY customer_id
               ORDER BY order_date DESC, order_id DESC
           ) AS row_num
    FROM Orders
)
SELECT c.customer_name, r.order_id, r.order_date, r.amount
FROM ranked_orders r
JOIN Customer c ON c.customer_id = r.customer_id
WHERE r.row_num = 1
ORDER BY c.customer_id;
```
Expected latest orders: Amit 1003, Pooja 1005, Rahul 1004, Sana 1006. Karan has no order and is not returned.

## Common mistakes
- Initializing the maximum window sum to zero, which fails when every value is negative.
- Forgetting to enforce all three REST API filters.
- Using RANK instead of DENSE_RANK for the third distinct salary.
- Forgetting the order_id tie-breaker for orders on the same date.
