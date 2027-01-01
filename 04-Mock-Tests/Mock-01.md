# Mock Test 01 — Products and Subarray Sum

**Time:** 75 minutes · **Marks:** 30

Attempt all three sections. The matching solution is in the Solutions folder.

## Section A — C# Problem Solving (10 marks)

### Count subarrays with a target sum
Given an integer array and a target value, count the number of contiguous subarrays whose sum equals the target. The answer can be large, so return a `long`.

**Method signature**
```csharp
static long CountSubarrays(int[] arr, long target)
```

**Input**
```text
5
1 2 3 -2 2
3
```

**Output**
```text
4
```

**Constraints:** 1 <= n <= 200000; -10^9 <= arr[i] <= 10^9; -10^14 <= target <= 10^14.

A brute-force O(n²) solution may time out. Aim for O(n) average time.

## Section B — REST API / JSON (10 marks)

An API returns product records in pages. Each response has `total_pages` and a `data` array. Implement a method that processes every page and returns:
- the number of products whose category is exactly `Books`, `active` is true, and price is at least the given minimum;
- the sum of their prices.

**Method signature**
```csharp
static (int Count, long Total) Analyze(
    Func<int, string> fetchPage, string category, int minPrice)
```

Page 1:
```json
{"total_pages":2,"data":[
  {"name":"Notebook","category":"Books","price":120,"active":true},
  {"name":"Pen","category":"Books","price":80,"active":true},
  {"name":"Toy","category":"Toys","price":200,"active":true}
]}
```

Page 2:
```json
{"total_pages":2,"data":[
  {"name":"Textbook","category":"Books","price":150,"active":true},
  {"name":"Novel","category":"Books","price":180,"active":false},
  {"name":"Diary","category":"Books","price":100,"active":true}
]}
```

For category = `Books` and minPrice = 100, expected result:
```text
Count = 3
Total = 370
```

Use `System.Text.Json`. Do not process only the first page.

## Section C — SQL (10 marks)

Use the sample database from the SQL module.

1. Display department names and average salaries for departments whose average salary is greater than 65000. (4 marks)
2. Find the second highest distinct salary in Employee. Return one column named `second_highest_salary`. If it does not exist, return NULL. (3 marks)
3. Display every customer and their total order amount, including customers with no orders. Show zero instead of NULL for customers without orders. (3 marks)

**SQL dialect:** MySQL 8.
