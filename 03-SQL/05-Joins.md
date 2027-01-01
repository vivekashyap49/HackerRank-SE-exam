# 05 — SQL joins

A JOIN combines related rows using a condition.

## INNER JOIN
Returns only rows with a match in both tables.
```sql
SELECT e.emp_name, d.dept_name
FROM Employee e
INNER JOIN Department d
    ON e.dept_id = d.dept_id;
```

## LEFT JOIN
Returns every row from the left table and matching rows from the right. Unmatched right-side columns become NULL.
```sql
SELECT d.dept_name, e.emp_name
FROM Department d
LEFT JOIN Employee e
    ON d.dept_id = e.dept_id;
```

To count employees including departments with zero employees:
```sql
SELECT d.dept_name, COUNT(e.emp_id) AS employee_count
FROM Department d
LEFT JOIN Employee e
    ON d.dept_id = e.dept_id
GROUP BY d.dept_id, d.dept_name;
```
Use COUNT(e.emp_id), not COUNT(*), because the unmatched left-side row still exists.

## RIGHT JOIN
Returns every row from the right table and matching left-side rows. Often the same result can be expressed by swapping table order and using LEFT JOIN.

## SELF JOIN
Join a table to itself. Example: employee and manager names.
```sql
SELECT e.emp_name AS employee,
       m.emp_name AS manager
FROM Employee e
LEFT JOIN Employee m
    ON e.manager_id = m.emp_id;
```

## CROSS JOIN
Returns every possible pair of rows. If the first table has 3 rows and the second has 4, result has 12 rows.

## Join more than two tables
```sql
SELECT o.order_id, c.customer_name, o.amount
FROM Orders o
INNER JOIN Customer c
    ON o.customer_id = c.customer_id;
```

## Find rows with no match
```sql
SELECT d.dept_name
FROM Department d
LEFT JOIN Employee e
    ON d.dept_id = e.dept_id
WHERE e.emp_id IS NULL;
```

## Common mistakes
- Do not forget the ON condition.
- Use table aliases to avoid ambiguous column names.
- A filter on the right table in WHERE can turn a LEFT JOIN into an effective INNER JOIN. If you want to preserve unmatched left rows, consider putting that filter in the ON clause.
