# Mock Test 04 — Balanced Brackets and Support Tickets

**Time:** 75 minutes · **Marks:** 30

## Section A — C# Problem Solving (10 marks)

### Balanced brackets
Given a string containing parentheses `()`, curly braces `{}` and square brackets `[]`, determine whether the brackets are correctly matched and nested. Ignore every non-bracket character.

**Method signature**
```csharp
static bool IsBalanced(string text)
```

**Examples**
- `({[]})` → true
- `([)]` → false
- `hello (world)` → true
- `((` → false
- `abc` → true

Use a Stack. Aim for O(n) time.

## Section B — REST API / JSON (10 marks)

A paginated support-ticket API returns objects with `ticketId`, `status`, `priority` and `points`. Count tickets whose status is exactly `OPEN` and priority is at least 3. Also return the sum of their points.

**Method signature**
```csharp
static (int Count, long TotalPoints) AnalyzeTickets(
    Func<int, string> fetchPage)
```

Page 1:
```json
{"total_pages":2,"data":[
  {"ticketId":1,"status":"OPEN","priority":3,"points":5},
  {"ticketId":2,"status":"CLOSED","priority":4,"points":8},
  {"ticketId":3,"status":"OPEN","priority":2,"points":3}
]}
```

Page 2:
```json
{"total_pages":2,"data":[
  {"ticketId":4,"status":"OPEN","priority":4,"points":2},
  {"ticketId":5,"status":"OPEN","priority":5,"points":7},
  {"ticketId":6,"status":"CLOSED","priority":5,"points":9},
  {"ticketId":7,"status":"OPEN","priority":3,"points":4}
]}
```

Expected: Count = 3; TotalPoints = 16.

Use `System.Text.Json` and process every page.

## Section C — SQL (10 marks)

Use the sample SQL database.

1. Display each employee's name and their manager's name. Include employees without a manager. (4 marks)
2. Find employees hired on or after 1 January 2022. Return name and hire date, sorted by hire date. (3 marks)
3. Display department name, employee count and average salary, including departments with no employees. (3 marks)

**SQL dialect:** MySQL 8.
