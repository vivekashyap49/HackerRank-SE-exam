# 09 — DDL, DML, constraints and transactions

## CREATE TABLE
```sql
CREATE TABLE Course
(
    course_id INT PRIMARY KEY,
    course_name VARCHAR(80) NOT NULL,
    fee DECIMAL(10, 2) DEFAULT 0,
    code VARCHAR(20) UNIQUE
);
```

## INSERT
```sql
INSERT INTO Course (course_id, course_name, fee, code)
VALUES (1, 'CSharp', 0, 'CS01');
```

## UPDATE
```sql
UPDATE Course
SET fee = 500
WHERE course_id = 1;
```
Always check the WHERE clause before running UPDATE. Without WHERE, every row is updated.

## DELETE
```sql
DELETE FROM Course
WHERE course_id = 1;
```
Without WHERE, all rows are deleted.

## ALTER and DROP
```sql
ALTER TABLE Course ADD duration_months INT;
DROP TABLE Course;
```
DROP removes the table definition and its data. TRUNCATE removes all rows while retaining the table structure; transactional and identity behaviour varies by database.

## Constraints
- PRIMARY KEY: unique and non-NULL row identifier.
- FOREIGN KEY: maintains referential integrity.
- UNIQUE: prevents duplicate values.
- NOT NULL: requires a value.
- CHECK: validates a condition (support varies by version).
- DEFAULT: supplies a default value.

## Transactions
A transaction groups operations into one logical unit.
```sql
START TRANSACTION;

UPDATE Account
SET balance = balance - 500
WHERE account_id = 1;

UPDATE Account
SET balance = balance + 500
WHERE account_id = 2;

COMMIT;
-- Use ROLLBACK instead of COMMIT if the transaction should be cancelled.
```
The exact transaction syntax and autocommit behaviour vary by database.

## ACID
- Atomicity: all operations succeed or none do.
- Consistency: constraints and rules remain valid.
- Isolation: concurrent transactions are controlled.
- Durability: committed changes persist.

For coding questions, SELECT is usually the main focus. Still understand basic INSERT, UPDATE, DELETE, keys and constraints.
