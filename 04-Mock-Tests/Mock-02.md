# Mock Test 02 — First Unique Character and Orders

**Time:** 75 minutes · **Marks:** 30

## Section A — C# Problem Solving (10 marks)

### First non-repeating character
Given a string, return its first character that occurs exactly once. The comparison is case-sensitive. Return null if every character repeats.

**Method signature**
```csharp
static char? FirstUnique(string text)
```

**Examples**
- Input: `swiss` → Output: `w`
- Input: `aabbcc` → Output: `null`
- Input: `aAbA` → Output: `b`

Aim for O(n) time.

## Section B — REST API / JSON (10 marks)

Each page contains an array named `data` and a `total_pages` value. Each order has `orderId`, `status` and integer `amount`.

Implement a method that returns the count and total amount of all orders whose status is exactly `PAID`, across every page.

**Method signature**
```csharp
static (int Count, long Total) AnalyzePaidOrders(
    Func<int, string> fetchPage)
```

Page 1:
```json
{"total_pages":2,"data":[
  {"orderId":1,"status":"PAID","amount":1200},
  {"orderId":2,"status":"PENDING","amount":800},
  {"orderId":3,"status":"PAID","amount":900}
]}
```

Page 2:
```json
{"total_pages":2,"data":[
  {"orderId":4,"status":"PAID","amount":1500},
  {"orderId":5,"status":"CANCELLED","amount":400},
  {"orderId":6,"status":"PAID","amount":700}
]}
```

Expected: Count = 4; Total = 4300.

Use `System.Text.Json`. Process all pages.

## Section C — SQL (10 marks)

Use the sample SQL database.

1. Find customers who have never placed an order. Return customer_id and customer_name. (3 marks)
2. Find the highest-paid employee(s) in each department. Include ties. Return employee name, department ID and salary. (4 marks)
3. Calculate total order amount for each month in 2024. Return month as `YYYY-MM` and total sales, sorted by month. (3 marks)

**SQL dialect:** MySQL 8.
