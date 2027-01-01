# SQL Last-Minute Revision

## 1. Query structure

```sql
SELECT columns
FROM table_name
JOIN another_table ON join_condition
WHERE row_condition
GROUP BY grouping_columns
HAVING aggregate_condition
ORDER BY sort_columns;
```

Simplified logical order:
FROM / JOIN → WHERE → GROUP BY → HAVING → SELECT → DISTINCT → ORDER BY → LIMIT.

## 2. Filtering

```sql
SELECT emp_name, salary
FROM Employee
WHERE salary >= 60000
  AND dept_id IN (10, 20)
ORDER BY salary DESC;
```

Remember:
- `BETWEEN x AND y` includes both boundaries.
- `LIKE 'A%'` starts with A.
- `LIKE '%a'` ends with a.
- `IS NULL` checks NULL values; `= NULL` is incorrect.
- `DISTINCT` removes duplicate result rows.

## 3. Aggregates and grouping

```sql
SELECT dept_id, COUNT(*) AS employee_count,
       AVG(salary) AS average_salary
FROM Employee
GROUP BY dept_id
HAVING AVG(salary) > 65000;
```

- WHERE filters rows before grouping.
- HAVING filters groups after aggregation.
- COUNT(*) counts rows.
- COUNT(column) ignores NULL values.
- COUNT(DISTINCT column) counts distinct non-NULL values.

## 4. JOINs

- INNER JOIN: only matching rows.
- LEFT JOIN: all rows from the left table and matching right rows.
- RIGHT JOIN: all rows from the right table and matching left rows.
- SELF JOIN: a table joined to itself, often for employee-manager relationships.

Zero-count pattern:

```sql
SELECT d.dept_name, COUNT(e.emp_id) AS employee_count
FROM Department d
LEFT JOIN Employee e ON e.dept_id = d.dept_id
GROUP BY d.dept_id, d.dept_name;
```

Use COUNT(e.emp_id), not COUNT(*), so a department with no employee returns 0.

## 5. Subqueries

Second highest distinct salary:

```sql
SELECT MAX(salary) AS second_highest_salary
FROM Employee
WHERE salary < (SELECT MAX(salary) FROM Employee);
```

Rows above the overall average:

```sql
SELECT emp_name, salary
FROM Employee
WHERE salary > (SELECT AVG(salary) FROM Employee);
```

Customers with no orders:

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

## 6. Window functions

```sql
SELECT emp_name, dept_id, salary,
       DENSE_RANK() OVER
       (
           PARTITION BY dept_id
           ORDER BY salary DESC
       ) AS salary_rank
FROM Employee;
```

- ROW_NUMBER: unique sequential number, even for ties.
- RANK: ties share rank; later ranks have gaps.
- DENSE_RANK: ties share rank; no gaps.
- PARTITION BY: starts ranking separately for each group.

Use DENSE_RANK for the Nth distinct salary. Use ROW_NUMBER with a deterministic tie-breaker when exactly one row per group is needed.

## 7. CASE and NULL

```sql
SELECT emp_name,
       CASE
           WHEN salary >= 80000 THEN 'High'
           WHEN salary >= 60000 THEN 'Medium'
           ELSE 'Entry'
       END AS salary_band
FROM Employee;
```

Use `COALESCE(value, 0)` when the question asks to replace NULL with zero. Do not replace NULL automatically if the question expects NULL.

## 8. Dialect reminder

| Task | MySQL | SQL Server | PostgreSQL |
|---|---|---|---|
| Limit rows | LIMIT 5 | TOP (5) / OFFSET FETCH | LIMIT 5 |
| Current date | CURDATE() | CAST(GETDATE() AS date) | CURRENT_DATE |
| Format month | DATE_FORMAT(date, '%Y-%m') | FORMAT(date, 'yyyy-MM') | TO_CHAR(date, 'YYYY-MM') |

Use the dialect specified by the assessment. Modern versions of all three support common window functions.
