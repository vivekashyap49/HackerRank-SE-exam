# Mock Test 05 — Sliding Window and Sales

**Time:** 75 minutes · **Marks:** 30

## Section A — C# Problem Solving (10 marks)

### Maximum sum of a fixed-size subarray
Given an integer array and a positive integer k, find the maximum sum of any contiguous subarray containing exactly k elements. Return a long.

**Method signature**
```csharp
static long MaximumWindowSum(int[] arr, int k)
```

**Examples**
- arr = [2, 1, 5, 1, 3, 2], k = 3 → 9
- arr = [-5, -2, -8], k = 2 → -7

**Constraints:** 1 <= k <= n <= 200000; array values may be negative. Use O(n) time and O(1) extra space.

## Section B — REST API / JSON (10 marks)

A paginated sales API returns objects with `category`, `status` and integer `amount`. Count and sum all records where category is exactly `Grocery`, status is exactly `DELIVERED`, and amount is at least 500.

**Method signature**
```csharp
static (int Count, long Revenue) AnalyzeSales(
    Func<int, string> fetchPage)
```

Page 1:
```json
{"total_pages":2,"data":[
  {"category":"Grocery","status":"DELIVERED","amount":700},
  {"category":"Grocery","status":"PENDING","amount":900},
  {"category":"Electronics","status":"DELIVERED","amount":1200}
]}
```

Page 2:
```json
{"total_pages":2,"data":[
  {"category":"Grocery","status":"DELIVERED","amount":500},
  {"category":"Grocery","status":"DELIVERED","amount":450},
  {"category":"Grocery","status":"DELIVERED","amount":800},
  {"category":"Grocery","status":"RETURNED","amount":1000}
]}
```

Expected: Count = 3; Revenue = 2000.

Use `System.Text.Json` and process all pages.

## Section C — SQL (10 marks)

Use the sample SQL database.

1. Find the third highest distinct salary. Return one column named `third_highest_salary`. (3 marks)
2. Rank employees by salary within each department using DENSE_RANK, highest salary first. Return employee name, department ID, salary and rank. (3 marks)
3. Find the latest order for each customer who has placed at least one order. If a customer has two orders on the same date, choose the larger order_id. (4 marks)

**SQL dialect:** MySQL 8.
