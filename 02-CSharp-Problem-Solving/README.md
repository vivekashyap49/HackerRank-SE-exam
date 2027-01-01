# C# Problem Solving — Beginner to Exam Level

This module builds the C# skills needed for coding assessments. Examples use simple loops and collections before introducing LINQ.

## Study order
1. [Input and output template](01-Input-Template.cs)
2. [Arrays](02-Arrays.cs)
3. [Strings](03-Strings.cs)
4. [List](04-List.cs)
5. [Dictionary and HashSet](05-Dictionary-HashSet.cs)
6. [Sorting and searching](06-Sorting-Searching.cs)
7. [Stack and queue](07-Stack-Queue.cs)
8. [LINQ basics](08-LINQ.cs)
9. [Common problem-solving patterns](09-Problem-Patterns.cs)
10. [12 original practice questions](10-Practice-Questions.md)
11. [Solutions and local test cases](11-Practice-Solutions.cs)
12. [Quick revision sheet](12-Cheat-Sheet.md)

## How to run
Create a console project:
```bash
dotnet new console -n CSharpPractice
cd CSharpPractice
dotnet run
```
Copy only one standalone `.cs` example at a time into `Program.cs`, then run `dotnet run`. The practice-solution file has its own test harness.

## HackerRank submission rules
- Read the complete input and output format.
- If a class and method signature are supplied, keep them exactly as given.
- Return the requested value; do not print prompts or extra labels.
- Use `long` when a sum can exceed the `int` range.
- Check empty arrays, one element, duplicates, negative values and boundary inputs.
- Do not assume an array is sorted unless the question says so.
- These are original practice questions, not actual TCS exam questions.
