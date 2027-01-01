# Final Revision Test

**Suggested time:** 60 minutes · **Total:** 20 marks

This is an original practice assessment, not an official TCS exam paper. Attempt all sections before opening the solutions.

## Section A — C# Problem Solving (8 marks)

### Question 1 — Second largest distinct element (4 marks)

Write a method that returns the second largest distinct number in an integer array. Return null if fewer than two distinct values exist.

**Method signature**
```csharp
static int? SecondLargestDistinct(int[] arr)
```

Examples:
- `[10, 5, 10, 8, 3]` → 8
- `[4, 4, 4]` → null
- `[-5, -2, -8]` → -5
- `[]` → null

Try for O(n) time and O(1) extra space.

### Question 2 — Remove duplicates, preserve order (4 marks)

Return a list containing each value only once, preserving the first occurrence order.

**Method signature**
```csharp
static List<int> RemoveDuplicates(int[] arr)
```

Example:
- Input: `[2, 1, 2, 3, 1, 4]`
- Output: `[2, 1, 3, 4]`

Aim for O(n) average time.

## Section B — REST API / JSON (6 marks)

### Question 3 — Filter paginated products

An API returns product data in pages. Each record has `category`, `price` and `available`.

Count and sum the prices of all products where:
- category is exactly `Electronics`;
- available is true;
- price is greater than or equal to the supplied minimum.

**Method signature**
```csharp
static (int Count, long TotalPrice) AnalyzeProducts(
    Func<int, string> fetchPage, int minPrice)
```

Page 1:
```json
{"total_pages":2,"data":[
  {"category":"Electronics","price":1200,"available":true},
  {"category":"Electronics","price":800,"available":true},
  {"category":"Books","price":900,"available":true}
]}
```

Page 2:
```json
{"total_pages":2,"data":[
  {"category":"Electronics","price":1500,"available":true},
  {"category":"Electronics","price":2000,"available":false},
  {"category":"Electronics","price":1000,"available":true}
]}
```

For minPrice = 1000, expected result:
- Count = 3
- TotalPrice = 3700

Use `System.Text.Json`. Process all pages.

## Section C — SQL (6 marks)

Use the sample database from [03-SQL/02-Sample-Database.sql](../03-SQL/02-Sample-Database.sql). Use MySQL 8 syntax.

### Question 4 — Employees above department average (2 marks)

Return employee name, department ID and salary for employees whose salary is strictly greater than their own department's average salary.

### Question 5 — Department employee count (2 marks)

Display every department and its employee count, including departments with no employees.

### Question 6 — Second highest distinct salary (2 marks)

Return the second highest distinct salary in Employee using a single column named `second_highest_salary`.

## Self-scoring guide

- 17–20: Good practice-test performance; still review every incorrect answer.
- 13–16: Revisit the topics where marks were lost, then retry.
- 0–12: Work through the relevant topic notes and earlier mock tests before attempting again.

This is a personal study rubric only. It is not an official TCS cutoff or pass mark.
