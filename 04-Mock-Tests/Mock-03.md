# Mock Test 03 — Array Rotation and User Records

**Time:** 75 minutes · **Marks:** 30

## Section A — C# Problem Solving (10 marks)

### Rotate array right
Rotate an integer array to the right by k positions, in place. k may be larger than the array length. If the array is empty, do nothing.

**Method signature**
```csharp
static void RotateRight(int[] arr, int k)
```

**Example**
- Input: arr = [1, 2, 3, 4, 5], k = 2
- Output: [4, 5, 1, 2, 3]

- Input: arr = [1, 2, 3, 4, 5], k = 7
- Output: [4, 5, 1, 2, 3]

Try to solve in O(n) time and O(1) extra space.

## Section B — REST API / JSON (10 marks)

A paginated API returns user objects with `name`, `age` and `completed`. Process every page and return the names of users who are at least 18 years old and have `completed = true`. Sort the names in ascending ordinal order.

**Method signature**
```csharp
static List<string> GetEligibleUsers(Func<int, string> fetchPage)
```

Page 1:
```json
{"total_pages":2,"data":[
  {"name":"Ana","age":20,"completed":true},
  {"name":"Bob","age":17,"completed":true},
  {"name":"Cara","age":25,"completed":false}
]}
```

Page 2:
```json
{"total_pages":2,"data":[
  {"name":"Dan","age":18,"completed":true},
  {"name":"Eva","age":30,"completed":true}
]}
```

Expected output:
```text
Ana
Dan
Eva
```

Use `System.Text.Json`. The final order must be deterministic.

## Section C — SQL (10 marks)

Use the sample SQL database.

1. Find employees earning strictly more than the average salary of their own department. Return employee name, department ID and salary. (4 marks)
2. Display all departments with employee counts, including departments with zero employees. (3 marks)
3. Find salary values that occur more than once, along with their occurrence count. (3 marks)

**SQL dialect:** MySQL 8.
