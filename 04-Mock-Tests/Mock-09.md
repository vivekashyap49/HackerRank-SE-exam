# Mock Test 09 — Two Sum and Delivery Records

**Time:** 75 minutes · **Marks:** 30

## Section A — C# Problem Solving (10 marks)

### Two Sum
Given an integer array and a target, return the indices of two different elements whose values add up to the target. Return the first pair found while scanning from left to right. If no pair exists, return `[-1, -1]`.

**Method signature**
```csharp
static int[] TwoSum(int[] arr, int target)
```

**Examples**
- arr = `[2, 7, 11, 15]`, target = 9 → `[0, 1]`
- arr = `[3, 3]`, target = 6 → `[0, 1]`
- arr = `[1, 2, 3]`, target = 10 → `[-1, -1]`

Aim for O(n) average time using a Dictionary.

## Section B — REST API / JSON (10 marks)

A paginated delivery API returns `deliveryId`, `status` and `amount`. Count and sum deliveries whose status is exactly `DELIVERED` and amount is at least 1000.

**Method signature**
```csharp
static (int Count, long TotalAmount) AnalyzeDeliveries(
    Func<int, string> fetchPage)
```

Page 1:
```json
{"total_pages":2,"data":[
  {"deliveryId":1,"status":"DELIVERED","amount":1200},
  {"deliveryId":2,"status":"PENDING","amount":2000},
  {"deliveryId":3,"status":"DELIVERED","amount":800}
]}
```

Page 2:
```json
{"total_pages":2,"data":[
  {"deliveryId":4,"status":"DELIVERED","amount":1500},
  {"deliveryId":5,"status":"CANCELLED","amount":3000},
  {"deliveryId":6,"status":"DELIVERED","amount":1000}
]}
```

Expected: Count = 3; TotalAmount = 3700.

Use `System.Text.Json` and process every page.

## Section C — SQL (10 marks)

Use the sample SQL database.

1. Find departments whose average employee salary is greater than the company's overall average salary. Return department name and average salary. (4 marks)
2. Find customers whose total order amount is greater than the average total amount spent per customer. Include customers with no orders when calculating the average. (3 marks)
3. Find the earliest-hired employee in each department. Return employee name, department name and hire date. (3 marks)

**SQL dialect:** MySQL 8.
