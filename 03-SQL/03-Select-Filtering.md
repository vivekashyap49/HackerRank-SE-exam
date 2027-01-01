# 03 — SELECT, WHERE, DISTINCT and ORDER BY

## Basic SELECT
```sql
SELECT emp_name, salary
FROM Employee;
```

Use explicit column names. `SELECT *` is useful for exploration but avoid it when the question asks for specific output columns.

## WHERE conditions
```sql
SELECT emp_name, salary
FROM Employee
WHERE salary > 60000;
```

Operators: =, <>, !=, >, <, >=, <=.

Combine conditions:
```sql
SELECT emp_name
FROM Employee
WHERE dept_id = 10 AND salary >= 75000;

SELECT emp_name
FROM Employee
WHERE dept_id = 20 OR dept_id = 30;
```

## IN, BETWEEN and LIKE
```sql
SELECT emp_name FROM Employee
WHERE dept_id IN (10, 30);

SELECT emp_name FROM Employee
WHERE salary BETWEEN 50000 AND 70000;

SELECT emp_name FROM Employee
WHERE emp_name LIKE 'A%';
```
- IN checks membership in a list.
- BETWEEN includes both endpoints.
- LIKE: % means any number of characters; _ means exactly one character.
- Case sensitivity depends on collation/database.

## DISTINCT and sorting
```sql
SELECT DISTINCT dept_id
FROM Employee;

SELECT emp_name, salary
FROM Employee
ORDER BY salary DESC, emp_name ASC;
```

## Limiting rows (MySQL)
```sql
SELECT emp_name, salary
FROM Employee
ORDER BY salary DESC
LIMIT 3;
```
For SQL Server use `SELECT TOP (3) ... ORDER BY ...`. For PostgreSQL, LIMIT also works.

## Common mistakes
- Use `IS NULL`, not `= NULL`.
- Put text values in quotes.
- Use AND/OR with parentheses when mixing conditions.
- ORDER BY is required when the question expects a particular order.
- BETWEEN includes both start and end values.
