# 30 Original SQL Practice Questions

Run the sample schema from 02-Sample-Database.sql first. Use MySQL 8 syntax unless your platform specifies another dialect. Do not open the solution file until you have attempted the questions.

## SELECT and filtering
1. Display employee names and salaries.
2. Display the unique department IDs present in Employee.
3. Find employees whose salary is greater than 60000.
4. Find employees with salary between 55000 and 75000, inclusive.
5. Find employees whose names start with 'A'.
6. Display all employees ordered by salary descending and then name ascending.

## Aggregates and grouping
7. Count all employees.
8. Find the average salary of all employees.
9. Display employee count for each department.
10. Display departments whose average salary is greater than 65000.
11. Find the total salary paid by each department, highest payroll first.
12. Count distinct cities represented in Customer.

## Joins
13. Display employee name with department name.
14. Display every department and its employee count, including departments with zero employees.
15. Display each employee and their manager name.
16. Find departments that have no employees.
17. Display order ID, customer name and order amount.
18. Display every customer and their total order amount, including customers with no orders.

## Subqueries and advanced queries
19. Find employees earning more than the company average salary.
20. Find employees earning more than their own department's average salary.
21. Find the second highest distinct salary.
22. Find the third highest distinct salary using DENSE_RANK.
23. Find salary values that occur more than once.
24. Find the highest-paid employee(s) in each department, including ties.

## Window functions, dates and CASE
25. Rank all employees by salary using DENSE_RANK.
26. Rank employees by salary within each department.
27. Display a running total of employee salaries ordered by hire date.
28. Display employee name and a salary band: High (>=80000), Medium (>=60000), otherwise Entry.
29. Find the latest order for each customer who has placed at least one order.
30. Calculate total sales for each month, ordered by month.

## Expected checks
- Q7 returns 10.
- Q8 returns 68000.
- Q14 includes Legal with employee_count 0.
- Q16 returns Legal.
- Q21 returns 80000.
- Q22 returns 75000.
- Q23 includes 75000, 70000 and 55000.
- Q24 returns one or more top-paid employees per department; Legal has none.
- Q29 returns no row for customer Karan.
- Q30 returns three months: 2024-01, 2024-02 and 2024-03.

These are original study questions, not official or leaked exam questions.
