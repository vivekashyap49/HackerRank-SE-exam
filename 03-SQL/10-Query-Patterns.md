# 10 — Common SQL exam query patterns

Assume the sample schema in 02-Sample-Database.sql.

## 1. Second highest distinct salary
```sql
SELECT MAX(salary) AS second_highest
FROM Employee
WHERE salary < (SELECT MAX(salary) FROM Employee);
```

## 2. Nth highest distinct salary (MySQL 8)
```sql
WITH ranked AS
(
    SELECT salary,
           DENSE_RANK() OVER (ORDER BY salary DESC) AS rnk
    FROM Employee
)
SELECT DISTINCT salary
FROM ranked
WHERE rnk = 3;
```

## 3. Employees earning more than company average
```sql
SELECT emp_name, salary
FROM Employee
WHERE salary > (SELECT AVG(salary) FROM Employee);
```

## 4. Employees earning more than their department average
```sql
SELECT e.emp_name, e.salary, e.dept_id
FROM Employee e
WHERE e.salary >
(
    SELECT AVG(e2.salary)
    FROM Employee e2
    WHERE e2.dept_id = e.dept_id
);
```

## 5. Top salary in each department (include ties)
Use DENSE_RANK partitioned by dept_id and filter rank = 1.

## 6. Departments with no employees
Use LEFT JOIN and WHERE employee primary key IS NULL, or use NOT EXISTS.

## 7. Find duplicate values
```sql
SELECT salary, COUNT(*) AS occurrences
FROM Employee
GROUP BY salary
HAVING COUNT(*) > 1;
```

## 8. Find customers with no orders
Use NOT EXISTS with Orders correlated on customer_id.

## 9. Count children while retaining parent rows with zero children
LEFT JOIN and COUNT(child.primary_key), not COUNT(*).

## 10. Top N rows
Use ORDER BY with LIMIT in MySQL/PostgreSQL. Use TOP or OFFSET/FETCH in SQL Server.

## 11. Difference between WHERE and HAVING
WHERE filters individual records before grouping. HAVING filters aggregated groups.

## 12. COUNT(*) versus COUNT(column)
COUNT(*) counts rows; COUNT(column) counts only non-NULL values.

## 13. UNION versus UNION ALL
UNION removes duplicate rows; UNION ALL keeps duplicates and is usually faster.

## 14. ROW_NUMBER versus RANK versus DENSE_RANK
ROW_NUMBER gives unique sequence numbers; RANK leaves gaps after ties; DENSE_RANK does not leave gaps.

## 15. LEFT JOIN filter placement
A filter in WHERE can remove NULL-extended rows. To keep unmatched left rows, put right-table matching conditions in ON when appropriate.
