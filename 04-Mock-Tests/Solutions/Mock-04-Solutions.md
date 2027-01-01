# Mock 04 — Solutions

## Section A — Balanced brackets

```csharp
using System.Collections.Generic;

static bool IsBalanced(string text)
{
    Stack<char> stack = new Stack<char>();

    foreach (char ch in text)
    {
        if (ch == '(' || ch == '{' || ch == '[')
        {
            stack.Push(ch);
        }
        else if (ch == ')' || ch == '}' || ch == ']')
        {
            if (stack.Count == 0)
                return false;

            char top = stack.Pop();

            if (ch == ')' && top != '(')
                return false;

            if (ch == '}' && top != '{')
                return false;

            if (ch == ']' && top != '[')
                return false;
        }
    }

    return stack.Count == 0;
}
```

Time: O(n). Space: O(n) in the worst case.

## Section B — Support tickets

```csharp
using System;
using System.Text.Json;

static (int Count, long TotalPoints) AnalyzeTickets(
    Func<int, string> fetchPage)
{
    int count = 0;
    long totalPoints = 0;
    int totalPages = 1;

    for (int page = 1; page <= totalPages; page++)
    {
        using (JsonDocument doc = JsonDocument.Parse(fetchPage(page)))
        {
            JsonElement root = doc.RootElement;
            totalPages = root.GetProperty("total_pages").GetInt32();

            foreach (JsonElement ticket in root.GetProperty("data").EnumerateArray())
            {
                string status = ticket.GetProperty("status").GetString();
                int priority = ticket.GetProperty("priority").GetInt32();

                if (status == "OPEN" && priority >= 3)
                {
                    count++;
                    totalPoints += ticket.GetProperty("points").GetInt32();
                }
            }
        }
    }

    return (count, totalPoints);
}
```

Expected: Count = 3; TotalPoints = 16.

## Section C — SQL

### 1. Employee and manager names
```sql
SELECT e.emp_name AS employee_name,
       m.emp_name AS manager_name
FROM Employee e
LEFT JOIN Employee m ON m.emp_id = e.manager_id
ORDER BY e.emp_id;
```

### 2. Employees hired on or after 1 January 2022
```sql
SELECT emp_name, hire_date
FROM Employee
WHERE hire_date >= '2022-01-01'
ORDER BY hire_date, emp_id;
```
Expected: Meera, Kabir, Rohan, Vivek, Ishan and Zoya.

### 3. Department count and average salary, including empty departments
```sql
SELECT d.dept_name,
       COUNT(e.emp_id) AS employee_count,
       AVG(e.salary) AS average_salary
FROM Department d
LEFT JOIN Employee e ON e.dept_id = d.dept_id
GROUP BY d.dept_id, d.dept_name
ORDER BY d.dept_id;
```
For Legal, employee_count is 0 and average_salary is NULL.

## Common mistakes
- Using INNER JOIN for employee-manager data and losing employees without managers.
- Comparing a date as a formatted string.
- Replacing the NULL average for an empty department with zero unless the question explicitly asks for it.
