# Mock 10 — Solutions

## Section A — Matrix diagonal difference

```csharp
static long DiagonalDifference(int[][] matrix)
{
    int n = matrix.Length;
    long primary = 0;
    long secondary = 0;

    for (int i = 0; i < n; i++)
    {
        primary += matrix[i][i];
        secondary += matrix[i][n - 1 - i];
    }

    return Math.Abs(primary - secondary);
}
```

Time: O(n). Extra space: O(1). The centre element of an odd-sized matrix belongs to both diagonals and is correctly included in both sums.

## Section B — Paginated review average

```csharp
using System;
using System.Text.Json;

static (int Count, double Average) AnalyzeReviews(
    Func<int, string> fetchPage)
{
    int count = 0;
    long totalScore = 0;
    int totalPages = 1;

    for (int page = 1; page <= totalPages; page++)
    {
        using (JsonDocument doc = JsonDocument.Parse(fetchPage(page)))
        {
            JsonElement root = doc.RootElement;
            totalPages = root.GetProperty("total_pages").GetInt32();

            foreach (JsonElement review in root.GetProperty("data").EnumerateArray())
            {
                bool active = review.GetProperty("active").GetBoolean();
                double score = review.GetProperty("score").GetDouble();

                if (active && score >= 70)
                {
                    count++;
                    totalScore += (long)score;
                }
            }
        }
    }

    double average = count == 0 ? 0 : (double)totalScore / count;
    return (count, average);
}
```

Expected: Count = 3; Average = 83.333333... . The sample scores are whole numbers, so a long accumulator is sufficient for this question.

## Section C — SQL

### 1. Employees in the top three distinct salary levels
```sql
WITH ranked AS
(
    SELECT emp_name, salary,
           DENSE_RANK() OVER (ORDER BY salary DESC) AS salary_rank
    FROM Employee
)
SELECT emp_name, salary, salary_rank
FROM ranked
WHERE salary_rank <= 3
ORDER BY salary_rank, emp_name;
```
Expected: Aarav (90000, rank 1), Sara (80000, rank 2), Meera and Kabir (75000, rank 3).

### 2. Conditional salary-band counts for every department
```sql
SELECT d.dept_name,
       COUNT(CASE WHEN e.salary >= 80000 THEN 1 END) AS high_count,
       COUNT(CASE WHEN e.salary >= 60000 AND e.salary < 80000 THEN 1 END) AS medium_count,
       COUNT(CASE WHEN e.salary < 60000 THEN 1 END) AS entry_count
FROM Department d
LEFT JOIN Employee e ON e.dept_id = d.dept_id
GROUP BY d.dept_id, d.dept_name
ORDER BY d.dept_id;
```
Expected:
- Engineering: High 1, Medium 2, Entry 0.
- HR: High 0, Medium 1, Entry 1.
- Sales: High 1, Medium 0, Entry 2.
- Finance: High 0, Medium 2, Entry 0.
- Legal: High 0, Medium 0, Entry 0.

### 3. Total order amount by customer city
```sql
SELECT c.city, COALESCE(SUM(o.amount), 0) AS total_order_amount
FROM Customer c
LEFT JOIN Orders o ON o.customer_id = c.customer_id
GROUP BY c.city
ORDER BY c.city;
```
Expected: Bengaluru = 5500; Chennai = 1500; Kolkata = 2900; Pune = 0.

## Common mistakes
- Using only the main diagonal or forgetting the reverse column index.
- Dividing integer values before converting to double.
- Using SUM(CASE...) without considering NULLs from an outer join; COUNT(CASE...) or COALESCE can be used carefully.
