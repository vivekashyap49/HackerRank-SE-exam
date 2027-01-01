# 07 — Window functions

Window functions calculate values across related rows without collapsing them into one row per group.

## ROW_NUMBER, RANK and DENSE_RANK
```sql
SELECT emp_name, dept_id, salary,
       ROW_NUMBER() OVER (ORDER BY salary DESC) AS row_num,
       RANK() OVER (ORDER BY salary DESC) AS salary_rank,
       DENSE_RANK() OVER (ORDER BY salary DESC) AS dense_salary_rank
FROM Employee;
```

For salaries 90000, 80000, 80000, 70000:
- ROW_NUMBER: 1, 2, 3, 4 (unique sequence; tie order may be arbitrary without a second sort key).
- RANK: 1, 2, 2, 4 (gaps after ties).
- DENSE_RANK: 1, 2, 2, 3 (no gaps).

## Rank within each department
```sql
SELECT emp_name, dept_id, salary,
       DENSE_RANK() OVER
       (
           PARTITION BY dept_id
           ORDER BY salary DESC
       ) AS dept_rank
FROM Employee;
```

## Highest-paid employee(s) in each department
```sql
WITH ranked AS
(
    SELECT emp_name, dept_id, salary,
           DENSE_RANK() OVER
           (
               PARTITION BY dept_id
               ORDER BY salary DESC
           ) AS rnk
    FROM Employee
)
SELECT emp_name, dept_id, salary
FROM ranked
WHERE rnk = 1;
```

## Running total
```sql
SELECT emp_name, hire_date, salary,
       SUM(salary) OVER
       (
           ORDER BY hire_date, emp_id
           ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW
       ) AS running_salary
FROM Employee;
```

## LAG and LEAD
Compare a row with the previous or next row.
```sql
SELECT emp_name, salary,
       LAG(salary) OVER (ORDER BY hire_date) AS previous_salary,
       LEAD(salary) OVER (ORDER BY hire_date) AS next_salary
FROM Employee;
```

## Exam tips
- PARTITION BY restarts the window calculation for each group.
- ORDER BY inside OVER controls calculation order; it does not guarantee final display order.
- Add a unique tie-breaker when ROW_NUMBER needs deterministic ordering.
- Use DENSE_RANK for the Nth distinct highest value.
