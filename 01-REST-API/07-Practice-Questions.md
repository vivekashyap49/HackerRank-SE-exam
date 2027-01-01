# Original REST API practice (five problems)
Attempt these before opening solutions. Use the same JSON structure for each question. The API is simulated with a function FetchPage(int page) returning a JSON string. Pages are 1-based. Each has total_pages and data. There are zero or more employee objects with name, salary (nonnegative integer) and department (case-sensitive string). All fields are present; names are non-null.

Page 1:
```json
{"total_pages":2,"data":[{"name":"Amit","salary":40000,"department":"IT"},{"name":"Rahul","salary":60000,"department":"IT"},{"name":"Neha","salary":70000,"department":"HR"}]}
```
Page 2:
```json
{"total_pages":2,"data":[{"name":"Vivek","salary":60000,"department":"IT"},{"name":"Zoya","salary":30000,"department":"HR"},{"name":"Anu","salary":60000,"department":"IT"}]}
```

## Q1 — Count employees
Return the number of employees whose salary >= threshold across all pages.
Input: 60000. Expected: 4. Input: 80000. Expected: 0.

## Q2 — Total salary by department
Return the sum of all salaries of the specified department as long.
Input: IT. Expected: 220000. Input: Sales. Expected: 0.

## Q3 — Highest-paid employee
For a given department, return the name of the highest-paid employee. If tied, return the alphabetically first name using ordinal comparison. No matching employee: return empty string.
Input: IT. Expected: Anu. Input: HR. Expected: Neha.

## Q4 — Sorted names
Return all names with salary >= threshold, sorted ordinal ascending, retaining duplicates.
Input: 60000. Expected: Anu, Neha, Rahul, Vivek.

## Q5 — Average salary
Return the floor of the average salary for a given department, or 0 if absent.
Input: IT. Expected: 55000. Input: HR. Expected: 50000.

## Constraints for practice
1 <= total_pages <= 100; each page has 0–1000 records; 0 <= salary <= 2,000,000,000. Use long for sums. Do not fetch the same page repeatedly. Try empty data, no match, threshold equality, tie across pages and large values.

[Solutions](08-Practice-Solutions.cs)
