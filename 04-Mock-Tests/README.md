# Full-Length HackerRank SE Practice Mocks

These are original practice simulations for the .NET/C# track. They are not actual or leaked TCS questions, and they do not guarantee the exact ILP exam structure.

## Suggested format per mock
- Duration: 75 minutes.
- Total: 30 marks.
- Section A — C# Problem Solving: 10 marks, suggested 25 minutes.
- Section B — REST API / JSON: 10 marks, suggested 25 minutes.
- Section C — SQL: 10 marks, suggested 25 minutes.

Use the SQL sample schema from [03-SQL/02-Sample-Database.sql](../03-SQL/02-Sample-Database.sql). SQL solutions use MySQL 8 syntax. The API exercises provide offline page fixtures so you can practise pagination and JSON processing without depending on internet availability. In a real API task, replace the fixture function with the supplied endpoint/HTTP request logic.

## Mock tests
| Mock | Main C# focus | REST API focus | SQL focus |
|---|---|---|---|
| [01](Mock-01.md) | Prefix sums / subarray count | Filter and aggregate paginated products | GROUP BY, subquery, LEFT JOIN |
| [02](Mock-02.md) | First unique character | Aggregate paginated orders | NOT EXISTS, ranking, monthly sales |
| [03](Mock-03.md) | Array rotation | Filter and sort paginated users | Correlated subquery, LEFT JOIN, duplicates |
| [04](Mock-04.md) | Balanced brackets | Filter paginated support tickets | SELF JOIN, date filter, aggregates |
| [05](Mock-05.md) | Sliding window | Aggregate paginated sales | Nth salary, DENSE_RANK, latest order |
| [06](Mock-06.md) | Move zeroes | Inventory filtering and sum | MAX, CASE, HAVING |
| [07](Mock-07.md) | Longest unique substring | Ticket filtering and sum | Duplicate values, averages, HAVING |
| [08](Mock-08.md) | First occurrence binary search | Eligible users and sorting | Top-N per group, average, counts |
| [09](Mock-09.md) | Two Sum | Delivery filtering and sum | Department/company averages, ROW_NUMBER |
| [10](Mock-10.md) | Matrix diagonal difference | Active review score average | DENSE_RANK, conditional aggregation, city sales |

## Solutions
Solutions are deliberately separate:
- [Mock 01 solutions](Solutions/Mock-01-Solutions.md)
- [Mock 02 solutions](Solutions/Mock-02-Solutions.md)
- [Mock 03 solutions](Solutions/Mock-03-Solutions.md)
- [Mock 04 solutions](Solutions/Mock-04-Solutions.md)
- [Mock 05 solutions](Solutions/Mock-05-Solutions.md)
- [Mock 06 solutions](Solutions/Mock-06-Solutions.md)
- [Mock 07 solutions](Solutions/Mock-07-Solutions.md)
- [Mock 08 solutions](Solutions/Mock-08-Solutions.md)
- [Mock 09 solutions](Solutions/Mock-09-Solutions.md)
- [Mock 10 solutions](Solutions/Mock-10-Solutions.md)

## Rules
1. Start a timer before opening a mock.
2. Do not open the matching solution while attempting it.
3. Write code in the language and runtime allowed by your actual assessment.
4. For C# coding, preserve the method signature if the platform provides one.
5. For REST API, process every page and do not hardcode sample answers.
6. For SQL, return only the requested columns and apply ordering only when required.
7. Record your score and the reason for every failed test case.

## Self-scoring
Each section is worth 10 marks. Award marks for correct logic, complete edge-case handling and correct output. A solution that only matches the sample input is not full credit. These marks are a self-study rubric, not an official TCS pass mark.

All ten original practice mocks are now available. Next: complete the final revision module.
