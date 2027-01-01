# 01 — Database and table basics

## What is SQL?
SQL means Structured Query Language. It is used to create, read, update and delete data in relational databases.

A database contains tables. A table contains rows (records) and columns (fields).

## Important terms
- Primary key: uniquely identifies each row; cannot be NULL.
- Foreign key: links a column to a key in another table.
- Unique: prevents duplicate values in a column or column combination.
- NOT NULL: requires a value.
- Default: supplies a value when one is not provided.
- JOIN: combines related rows from tables.
- Index: can speed up reads, but uses storage and can slow writes.

## SQL command groups
| Group | Commands | Purpose |
|---|---|---|
| DDL | CREATE, ALTER, DROP, TRUNCATE | Define database objects |
| DML | INSERT, UPDATE, DELETE | Change table data |
| DQL | SELECT | Read data |
| DCL | GRANT, REVOKE | Permissions |
| TCL | COMMIT, ROLLBACK, SAVEPOINT | Transactions |

## Logical query processing (simplified)
FROM / JOIN -> WHERE -> GROUP BY -> HAVING -> SELECT -> DISTINCT -> ORDER BY -> LIMIT.

This explains why WHERE filters rows before grouping, while HAVING filters groups after aggregation.

## Data types
- INT / BIGINT: whole numbers.
- DECIMAL(p,s): exact decimal values, useful for money.
- VARCHAR(n): variable-length text.
- DATE: calendar date.
- DATETIME / TIMESTAMP: date and time (details vary by database).
- BOOLEAN: true/false (implementation varies).

## NULL
NULL means missing or unknown, not zero and not an empty string.
Use `IS NULL` or `IS NOT NULL`, not `= NULL`.
Use `COALESCE(value, fallback)` to replace NULL in a result.

## Sample tables
The practice schema has:
- Department(dept_id, dept_name)
- Employee(emp_id, emp_name, dept_id, salary, manager_id, hire_date)
- Customer(customer_id, customer_name, city)
- Orders(order_id, customer_id, order_date, amount)

Employee.dept_id refers to Department.dept_id. Employee.manager_id refers to another employee. Orders.customer_id refers to Customer.customer_id.
