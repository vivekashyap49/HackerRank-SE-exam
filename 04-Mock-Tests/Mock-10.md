# Mock Test 10 — Matrix Diagonal Difference and Reviews

**Time:** 75 minutes · **Marks:** 30

## Section A — C# Problem Solving (10 marks)

### Diagonal difference
Given a square matrix, calculate the absolute difference between the sum of its primary diagonal and the sum of its secondary diagonal.

**Method signature**
```csharp
static long DiagonalDifference(int[][] matrix)
```

**Example**
```text
1 2 3
4 5 6
9 8 9
```

Primary diagonal = 1 + 5 + 9 = 15.  
Secondary diagonal = 3 + 5 + 9 = 17.  
Output = 2.

**Constraints:** 1 <= n <= 1000; matrix is n x n. Use long for the diagonal sums.

## Section B — REST API / JSON (10 marks)

A paginated review API returns records with `reviewId`, `active` and numeric `score`. Process every page and calculate the count and average score for active reviews whose score is at least 70.

**Method signature**
```csharp
static (int Count, double Average) AnalyzeReviews(
    Func<int, string> fetchPage)
```

Page 1:
```json
{"total_pages":2,"data":[
  {"reviewId":1,"active":true,"score":80},
  {"reviewId":2,"active":false,"score":90},
  {"reviewId":3,"active":true,"score":60}
]}
```

Page 2:
```json
{"total_pages":2,"data":[
  {"reviewId":4,"active":true,"score":70},
  {"reviewId":5,"active":true,"score":100},
  {"reviewId":6,"active":false,"score":75}
]}
```

Expected: Count = 3; Average = 83.333333... (approximately).

If no record matches, return Count = 0 and Average = 0.

Use `System.Text.Json`.

## Section C — SQL (10 marks)

Use the sample SQL database.

1. Find all employees whose salary is in the top three distinct salary levels across the company. Include ties. (3 marks)
2. For every department, count employees in High (salary >= 80000), Medium (salary >= 60000 and < 80000) and Entry (salary < 60000) bands. Include departments with no employees. (4 marks)
3. Display total order amount by customer city, including cities whose customers have no orders. (3 marks)

**SQL dialect:** MySQL 8.
