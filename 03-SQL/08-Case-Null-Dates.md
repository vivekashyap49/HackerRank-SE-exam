# 08 — CASE, NULL and date functions

## CASE
```sql
SELECT emp_name, salary,
       CASE
           WHEN salary >= 80000 THEN 'High'
           WHEN salary >= 60000 THEN 'Medium'
           ELSE 'Entry'
       END AS salary_band
FROM Employee;
```

## NULL checks and replacement
```sql
SELECT emp_name
FROM Employee
WHERE manager_id IS NULL;

SELECT emp_name, COALESCE(manager_id, 0) AS manager_id
FROM Employee;
```
COALESCE returns the first non-NULL argument. Use a fallback compatible with the column's data type.

## Date filtering
```sql
SELECT emp_name, hire_date
FROM Employee
WHERE hire_date >= '2022-01-01'
  AND hire_date < '2023-01-01';
```
A half-open range is often safer than extracting the year from every date column, especially when the column contains date-time values.

## MySQL 8 date examples
```sql
SELECT YEAR(hire_date) AS hire_year, COUNT(*) AS employee_count
FROM Employee
GROUP BY YEAR(hire_date);

SELECT DATE_FORMAT(order_date, '%Y-%m') AS order_month,
       SUM(amount) AS monthly_sales
FROM Orders
GROUP BY DATE_FORMAT(order_date, '%Y-%m')
ORDER BY order_month;
```

## String functions
```sql
SELECT UPPER(emp_name), LOWER(emp_name),
       LENGTH(emp_name), TRIM(emp_name)
FROM Employee;
```

## Important
Date and string function names differ by SQL dialect. Use the exact database selected by the assessment. Do not compare formatted date strings when a proper date comparison is available.
