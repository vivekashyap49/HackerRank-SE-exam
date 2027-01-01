-- Solutions for 30 original practice questions.
-- Run 02-Sample-Database.sql before these queries.

-- Q1
SELECT emp_name, salary
FROM Employee;

-- Q2
SELECT DISTINCT dept_id
FROM Employee;

-- Q3
SELECT emp_name, salary
FROM Employee
WHERE salary > 60000;

-- Q4
SELECT emp_name, salary
FROM Employee
WHERE salary BETWEEN 55000 AND 75000;

-- Q5
SELECT emp_name
FROM Employee
WHERE emp_name LIKE 'A%';

-- Q6
SELECT emp_name, salary
FROM Employee
ORDER BY salary DESC, emp_name ASC;

-- Q7
SELECT COUNT(*) AS employee_count
FROM Employee;

-- Q8
SELECT AVG(salary) AS average_salary
FROM Employee;

-- Q9
SELECT dept_id, COUNT(*) AS employee_count
FROM Employee
GROUP BY dept_id
ORDER BY dept_id;

-- Q10
SELECT d.dept_name, AVG(e.salary) AS average_salary
FROM Department d
JOIN Employee e ON e.dept_id = d.dept_id
GROUP BY d.dept_id, d.dept_name
HAVING AVG(e.salary) > 65000;

-- Q11
SELECT d.dept_name, SUM(e.salary) AS total_payroll
FROM Department d
JOIN Employee e ON e.dept_id = d.dept_id
GROUP BY d.dept_id, d.dept_name
ORDER BY total_payroll DESC;

-- Q12
SELECT COUNT(DISTINCT city) AS city_count
FROM Customer;

-- Q13
SELECT e.emp_name, d.dept_name
FROM Employee e
JOIN Department d ON d.dept_id = e.dept_id;

-- Q14
SELECT d.dept_name, COUNT(e.emp_id) AS employee_count
FROM Department d
LEFT JOIN Employee e ON e.dept_id = d.dept_id
GROUP BY d.dept_id, d.dept_name
ORDER BY d.dept_id;

-- Q15
SELECT e.emp_name AS employee,
       m.emp_name AS manager
FROM Employee e
LEFT JOIN Employee m ON m.emp_id = e.manager_id;

-- Q16
SELECT d.dept_name
FROM Department d
WHERE NOT EXISTS
(
    SELECT 1
    FROM Employee e
    WHERE e.dept_id = d.dept_id
);

-- Q17
SELECT o.order_id, c.customer_name, o.amount
FROM Orders o
JOIN Customer c ON c.customer_id = o.customer_id;

-- Q18
SELECT c.customer_name,
       COALESCE(SUM(o.amount), 0) AS total_order_amount
FROM Customer c
LEFT JOIN Orders o ON o.customer_id = c.customer_id
GROUP BY c.customer_id, c.customer_name
ORDER BY c.customer_id;

-- Q19
SELECT emp_name, salary
FROM Employee
WHERE salary > (SELECT AVG(salary) FROM Employee);

-- Q20
SELECT e.emp_name, e.salary, e.dept_id
FROM Employee e
WHERE e.salary >
(
    SELECT AVG(e2.salary)
    FROM Employee e2
    WHERE e2.dept_id = e.dept_id
);

-- Q21
SELECT MAX(salary) AS second_highest_salary
FROM Employee
WHERE salary < (SELECT MAX(salary) FROM Employee);

-- Q22
WITH ranked AS
(
    SELECT salary,
           DENSE_RANK() OVER (ORDER BY salary DESC) AS salary_rank
    FROM Employee
)
SELECT DISTINCT salary
FROM ranked
WHERE salary_rank = 3;

-- Q23
SELECT salary, COUNT(*) AS occurrences
FROM Employee
GROUP BY salary
HAVING COUNT(*) > 1
ORDER BY salary DESC;

-- Q24
WITH ranked AS
(
    SELECT emp_name, dept_id, salary,
           DENSE_RANK() OVER
           (
               PARTITION BY dept_id
               ORDER BY salary DESC
           ) AS dept_rank
    FROM Employee
)
SELECT emp_name, dept_id, salary
FROM ranked
WHERE dept_rank = 1
ORDER BY dept_id, emp_name;

-- Q25
SELECT emp_name, salary,
       DENSE_RANK() OVER (ORDER BY salary DESC) AS salary_rank
FROM Employee
ORDER BY salary_rank, emp_name;

-- Q26
SELECT emp_name, dept_id, salary,
       DENSE_RANK() OVER
       (
           PARTITION BY dept_id
           ORDER BY salary DESC
       ) AS department_rank
FROM Employee
ORDER BY dept_id, department_rank, emp_name;

-- Q27
SELECT emp_name, hire_date, salary,
       SUM(salary) OVER
       (
           ORDER BY hire_date, emp_id
           ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW
       ) AS running_salary
FROM Employee
ORDER BY hire_date, emp_id;

-- Q28
SELECT emp_name, salary,
       CASE
           WHEN salary >= 80000 THEN 'High'
           WHEN salary >= 60000 THEN 'Medium'
           ELSE 'Entry'
       END AS salary_band
FROM Employee;

-- Q29
WITH ranked_orders AS
(
    SELECT order_id, customer_id, order_date, amount,
           ROW_NUMBER() OVER
           (
               PARTITION BY customer_id
               ORDER BY order_date DESC, order_id DESC
           ) AS row_num
    FROM Orders
)
SELECT c.customer_name, r.order_id, r.order_date, r.amount
FROM ranked_orders r
JOIN Customer c ON c.customer_id = r.customer_id
WHERE r.row_num = 1
ORDER BY c.customer_id;

-- Q30
SELECT DATE_FORMAT(order_date, '%Y-%m') AS order_month,
       SUM(amount) AS monthly_sales
FROM Orders
GROUP BY DATE_FORMAT(order_date, '%Y-%m')
ORDER BY order_month;
