# Mock Test 06 — Move Zeroes and Inventory

**Time:** 75 minutes · **Marks:** 30

## Section A — C# Problem Solving (10 marks)

### Move zeroes to the end
Given an integer array, move all zeroes to the end while maintaining the relative order of non-zero elements. Modify the array in place.

**Method signature**
```csharp
static void MoveZeroes(int[] arr)
```

**Examples**
- Input: `[0, 1, 0, 3, 12]` → Output: `[1, 3, 12, 0, 0]`
- Input: `[0, 0, 0]` → Output: `[0, 0, 0]`
- Input: `[4, 2, 1]` → Output: `[4, 2, 1]`

Aim for O(n) time and O(1) extra space.

## Section B — REST API / JSON (10 marks)

A paginated inventory API returns products with `productId`, `stock` and `active`. Process every page and return:
- the count of products that are active and have stock greater than or equal to the supplied minimum;
- the sum of the stock of those products.

**Method signature**
```csharp
static (int Count, long TotalStock) AnalyzeInventory(
    Func<int, string> fetchPage, int minStock)
```

Page 1:
```json
{"total_pages":2,"data":[
  {"productId":1,"stock":12,"active":true},
  {"productId":2,"stock":4,"active":true},
  {"productId":3,"stock":20,"active":false}
]}
```

Page 2:
```json
{"total_pages":2,"data":[
  {"productId":4,"stock":8,"active":true},
  {"productId":5,"stock":15,"active":true},
  {"productId":6,"stock":10,"active":false}
]}
```

For minStock = 10, expected result: Count = 2; TotalStock = 27.

Use `System.Text.Json`. Do not process only the first page.

## Section C — SQL (10 marks)

Use the sample database from the SQL module.

1. Display every department and its maximum employee salary. Include departments with no employees. (3 marks)
2. Count employees in three salary bands: High (salary >= 80000), Medium (salary >= 60000 and < 80000), Entry (salary < 60000). Return one row per band. (4 marks)
3. Find customers who have placed at least two orders. Return customer name and order count. (3 marks)

**SQL dialect:** MySQL 8.
