# 06 — Subqueries and EXISTS

A subquery is a query inside another query.

## Scalar subquery
Returns one value.
```sql
SELECT emp_name, salary
FROM Employee
WHERE salary > (SELECT AVG(salary) FROM Employee);
```

## IN with a subquery
```sql
SELECT emp_name
FROM Employee
WHERE dept_id IN
(
    SELECT dept_id
    FROM Department
    WHERE dept_name IN ('Engineering', 'Sales')
);
```

## EXISTS
Checks whether a matching row exists.
```sql
SELECT d.dept_name
FROM Department d
WHERE EXISTS
(
    SELECT 1
    FROM Employee e
    WHERE e.dept_id = d.dept_id
);
```

## NOT EXISTS
Find departments with no employees.
```sql
SELECT d.dept_name
FROM Department d
WHERE NOT EXISTS
(
    SELECT 1
    FROM Employee e
    WHERE e.dept_id = d.dept_id
);
```

## Correlated subquery
The inner query refers to the current row of the outer query.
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

## Derived table
A subquery can appear in FROM and act as a temporary result.
```sql
SELECT dept_id, average_salary
FROM
(
    SELECT dept_id, AVG(salary) AS average_salary
    FROM Employee
    GROUP BY dept_id
) AS department_summary
WHERE average_salary > 65000;
```

## IN versus EXISTS
Both can solve many membership questions. EXISTS is particularly natural for checking whether at least one related row exists. Watch out for NULL values when using NOT IN; NOT EXISTS is often safer.
