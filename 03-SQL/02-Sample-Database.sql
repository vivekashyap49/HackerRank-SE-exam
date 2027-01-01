-- MySQL 8 sample database for this repository's SQL exercises.
CREATE DATABASE IF NOT EXISTS se_exam_practice;
USE se_exam_practice;

DROP TABLE IF EXISTS Orders;
DROP TABLE IF EXISTS Customer;
DROP TABLE IF EXISTS Employee;
DROP TABLE IF EXISTS Department;

CREATE TABLE Department
(
    dept_id INT PRIMARY KEY,
    dept_name VARCHAR(40) NOT NULL UNIQUE
);

CREATE TABLE Employee
(
    emp_id INT PRIMARY KEY,
    emp_name VARCHAR(50) NOT NULL,
    dept_id INT,
    salary DECIMAL(12, 2) NOT NULL,
    manager_id INT NULL,
    hire_date DATE NOT NULL,
    FOREIGN KEY (dept_id) REFERENCES Department(dept_id),
    FOREIGN KEY (manager_id) REFERENCES Employee(emp_id)
);

CREATE TABLE Customer
(
    customer_id INT PRIMARY KEY,
    customer_name VARCHAR(50) NOT NULL,
    city VARCHAR(50) NOT NULL
);

CREATE TABLE Orders
(
    order_id INT PRIMARY KEY,
    customer_id INT NOT NULL,
    order_date DATE NOT NULL,
    amount DECIMAL(12, 2) NOT NULL,
    FOREIGN KEY (customer_id) REFERENCES Customer(customer_id)
);

INSERT INTO Department (dept_id, dept_name) VALUES
(10, 'Engineering'),
(20, 'HR'),
(30, 'Sales'),
(40, 'Finance'),
(50, 'Legal');

INSERT INTO Employee
(emp_id, emp_name, dept_id, salary, manager_id, hire_date) VALUES
(1, 'Aarav', 10, 90000, NULL, '2021-01-15'),
(2, 'Meera', 10, 75000, 1, '2022-03-10'),
(3, 'Kabir', 10, 75000, 1, '2023-05-20'),
(4, 'Diya', 20, 60000, NULL, '2020-07-01'),
(5, 'Rohan', 20, 50000, 4, '2024-02-11'),
(6, 'Sara', 30, 80000, NULL, '2019-09-17'),
(7, 'Vivek', 30, 55000, 6, '2022-11-30'),
(8, 'Neha', 40, 70000, NULL, '2021-06-25'),
(9, 'Ishan', 40, 70000, 8, '2023-01-05'),
(10, 'Zoya', 30, 55000, 6, '2024-08-14');

INSERT INTO Customer (customer_id, customer_name, city) VALUES
(101, 'Amit', 'Kolkata'),
(102, 'Pooja', 'Bengaluru'),
(103, 'Rahul', 'Chennai'),
(104, 'Sana', 'Kolkata'),
(105, 'Karan', 'Pune');

INSERT INTO Orders (order_id, customer_id, order_date, amount) VALUES
(1001, 101, '2024-01-05', 1200.00),
(1002, 102, '2024-01-10', 2500.00),
(1003, 101, '2024-02-12', 800.00),
(1004, 103, '2024-02-20', 1500.00),
(1005, 102, '2024-03-01', 3000.00),
(1006, 104, '2024-03-15', 900.00);

-- Quick checks
SELECT * FROM Department;
SELECT * FROM Employee;
SELECT * FROM Customer;
SELECT * FROM Orders;
