# SQL — Beginner to Exam Level

This module uses **MySQL 8 syntax**, which is commonly available in online SQL practice environments. Always check the database dialect selected by the actual assessment. Core SELECT, JOIN and GROUP BY concepts are transferable, but pagination, date functions and auto-increment syntax can differ.

## Study order
1. [Database and table basics](01-Database-Basics.md)
2. [Sample schema and data](02-Sample-Database.sql)
3. [SELECT, WHERE and ORDER BY](03-Select-Filtering.md)
4. [Aggregate functions and GROUP BY](04-Aggregates-GroupBy.md)
5. [SQL joins](05-Joins.md)
6. [Subqueries and EXISTS](06-Subqueries.md)
7. [Window functions](07-Window-Functions.md)
8. [CASE, NULL and dates](08-Case-Null-Dates.md)
9. [DDL, DML and transactions](09-DDL-DML-Transactions.md)
10. [Common exam query patterns](10-Query-Patterns.md)
11. [30 original practice questions](11-Practice-Questions.md)
12. [Solutions](12-Practice-Solutions.sql)
13. [Quick revision sheet](13-Cheat-Sheet.md)

## Run the sample database
Open `02-Sample-Database.sql` in MySQL 8 or a compatible SQL editor and run it. It creates a database named `se_exam_practice` and four tables. If you cannot create databases in the platform, run the CREATE TABLE and INSERT statements in the provided schema instead.

## Recommended practice method
- Predict the result before executing the query.
- Write each query yourself before checking the solution file.
- Test ties, missing matches, duplicate values and NULLs.
- Do not use SELECT * in final answers unless all columns are requested.
- Check whether the question asks for rows, a count, a sum, or a distinct count.
- Read the expected output column names and sorting requirements carefully.

## Dialect differences
- MySQL: `LIMIT 5`, `AUTO_INCREMENT`, `DATE_FORMAT()`.
- SQL Server: `TOP (5)` or `OFFSET ... FETCH`, `IDENTITY`, `FORMAT()` / `CONVERT()`.
- PostgreSQL: `LIMIT 5`, `GENERATED ... AS IDENTITY`, `TO_CHAR()`.
- Window functions such as ROW_NUMBER, RANK and DENSE_RANK are available in modern versions of all three.
