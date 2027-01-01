# Mock Test 07 — Longest Unique Substring and Tickets

**Time:** 75 minutes · **Marks:** 30

## Section A — C# Problem Solving (10 marks)

### Longest substring without repeating characters
Given a string, return the length of the longest contiguous substring that contains no repeated characters. Comparison is case-sensitive.

**Method signature**
```csharp
static int LongestUniqueSubstring(string text)
```

**Examples**
- `abcabcbb` → 3
- `bbbbb` → 1
- `pwwkew` → 3
- `aAbA` → 3
- Empty string → 0

Aim for O(n) time.

## Section B — REST API / JSON (10 marks)

A paginated ticket API returns records with `ticketId`, `status`, `priority` and `points`. Count and sum the points for tickets whose status is exactly `OPEN` and priority is at least 4.

**Method signature**
```csharp
static (int Count, long TotalPoints) AnalyzeTickets(
    Func<int, string> fetchPage)
```

Page 1:
```json
{"total_pages":2,"data":[
  {"ticketId":1,"status":"OPEN","priority":4,"points":6},
  {"ticketId":2,"status":"OPEN","priority":2,"points":4},
  {"ticketId":3,"status":"CLOSED","priority":5,"points":10}
]}
```

Page 2:
```json
{"total_pages":2,"data":[
  {"ticketId":4,"status":"OPEN","priority":5,"points":8},
  {"ticketId":5,"status":"OPEN","priority":4,"points":3},
  {"ticketId":6,"status":"CLOSED","priority":4,"points":7}
]}
```

Expected: Count = 3; TotalPoints = 17.

Use `System.Text.Json` and process all pages.

## Section C — SQL (10 marks)

Use the sample SQL database.

1. Find employees whose salary is shared by at least one other employee. Return employee name and salary. (3 marks)
2. Display each customer and their average order amount. Include customers without orders and show 0 for their average. (4 marks)
3. Find departments that have more than two employees. Return department name and employee count. (3 marks)

**SQL dialect:** MySQL 8.
