# 04 — Aggregate functions and GROUP BY

Aggregate functions calculate one value from multiple rows.

| Function | Meaning |
|---|---|
| COUNT(*) | Number of rows |
| COUNT(column) | Number of non-NULL values |
| COUNT(DISTINCT column) | Number of unique non-NULL values |
| SUM(column) | Total |
| AVG(column) | Average |
| MIN(column) | Minimum |
| MAX(column) | Maximum |

## Whole-table aggregation
```sql
SELECT COUNT(*) AS employee_count,
       AVG(salary) AS average_salary,
       MAX(salary) AS highest_salary
FROM Employee;
```

## GROUP BY
```sql
SELECT dept_id,
       COUNT(*) AS employee_count,
       AVG(salary) AS average_salary
FROM Employee
GROUP BY dept_id;
```

Every selected expression must either be aggregated or be part of the GROUP BY (subject to database-specific functional dependency rules).

## HAVING
```sql
SELECT dept_id, AVG(salary) AS average_salary
FROM Employee
GROUP BY dept_id
HAVING AVG(salary) > 65000;
```

WHERE filters individual rows before grouping. HAVING filters groups after aggregation.

## Filter rows, then group
```sql
SELECT dept_id, SUM(salary) AS payroll
FROM Employee
WHERE hire_date >= '2022-01-01'
GROUP BY dept_id
HAVING SUM(salary) > 100000;
```

## Important NULL behaviour
- COUNT(*) counts all rows.
- COUNT(manager_id) ignores rows where manager_id is NULL.
- SUM and AVG ignore NULL values.
- If there are no non-NULL values, SUM and AVG can return NULL.
