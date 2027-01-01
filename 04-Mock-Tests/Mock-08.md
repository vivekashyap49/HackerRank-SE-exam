# Mock Test 08 — Binary Search and User Filtering

**Time:** 75 minutes · **Marks:** 30

## Section A — C# Problem Solving (10 marks)

### First occurrence in a sorted array
Given a sorted integer array that may contain duplicates, return the index of the first occurrence of the target. Return -1 if the target is not present.

**Method signature**
```csharp
static int FirstOccurrence(int[] arr, int target)
```

**Examples**
- arr = `[1, 2, 2, 2, 3, 4]`, target = 2 → 1
- arr = `[1, 2, 3]`, target = 5 → -1
- arr = `[]`, target = 1 → -1

Aim for O(log n) time.

## Section B — REST API / JSON (10 marks)

A paginated users API returns `name`, `age` and `active`. Process all pages and return the names of users who are active and at least 21 years old. Sort the final names in ascending ordinal order.

**Method signature**
```csharp
static List<string> GetEligibleUsers(Func<int, string> fetchPage)
```

Page 1:
```json
{"total_pages":2,"data":[
  {"name":"Ana","age":22,"active":true},
  {"name":"Ben","age":19,"active":true},
  {"name":"Cara","age":30,"active":false}
]}
```

Page 2:
```json
{"total_pages":2,"data":[
  {"name":"Dan","age":25,"active":true},
  {"name":"Eva","age":21,"active":true},
  {"name":"Faye","age":21,"active":false}
]}
```

Expected output:
```text
Ana
Dan
Eva
```

Use `System.Text.Json`.

## Section C — SQL (10 marks)

Use the sample SQL database.

1. Find the top two distinct salary levels in each department. Include all employees whose salary is in those levels. (4 marks)
2. Find orders whose amount is greater than the average amount of all orders. Return order ID and amount. (3 marks)
3. Display every customer and their order count, including customers with no orders. (3 marks)

**SQL dialect:** MySQL 8.
