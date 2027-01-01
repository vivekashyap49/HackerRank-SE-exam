# Final Exam Checklist

## Before starting
- Read the full question, constraints, input/output format and examples.
- Check whether the platform gives a method stub or expects a complete console program.
- Check the required language version and permitted libraries.
- Note whether the task asks for an index, value, count, sum, list or boolean.
- Identify whether comparison is case-sensitive and whether duplicates matter.

## C# problem solving
- Preserve the supplied class name, method name, parameters and return type.
- If a method stub is supplied, do not add another Main method.
- If standard input is expected, read input exactly as specified.
- Use `arr.Length` for array length and `list.Count` for List<T>.
- Use `long` for potentially large sums or products.
- Use Dictionary for frequency counts and fast key lookup.
- Use HashSet for uniqueness and duplicate detection.
- Use Stack for nested brackets; Queue for FIFO processing.
- Use binary search only when the input is sorted.
- Check empty input, one element, duplicates, negative values and boundary indexes.
- Do not sort if original order must be preserved.
- Avoid unnecessary nested loops when n can be large.

## REST API and JSON
- Read the endpoint, HTTP method, query parameters and response schema carefully.
- Check how the page number starts and how the API signals the final page.
- Process every page, not only page 1.
- Apply every filter exactly; check case, numeric boundary and boolean conditions.
- Parse the correct JSON properties and types.
- Handle an empty data array.
- Use the supplied HTTP client, request helper or library when one is provided.
- Do not assume an external NuGet package can be installed.
- Avoid hardcoded output and debug printing.
- Check whether the task expects a count, sum, average, sorted list or object.

## SQL
- Identify the required output columns and aliases first.
- Use WHERE for row filters and HAVING for aggregate filters.
- Use LEFT JOIN when rows without a match must still appear.
- Count the child primary key, not COUNT(*), for zero-count LEFT JOIN reports.
- Use IS NULL / IS NOT NULL, never = NULL.
- Use GROUP BY for aggregates and add every selected non-aggregated column as required by the SQL dialect.
- Use NOT EXISTS for reliable anti-match queries.
- Use DENSE_RANK for Nth distinct value and ties.
- Use ROW_NUMBER when exactly one row per group is required; add a deterministic tie-breaker.
- Check the SQL dialect before using LIMIT, TOP, DATE_FORMAT or other vendor-specific syntax.

## Final 2-minute check
1. Does the code compile?
2. Does it match the required signature and return type?
3. Did you test the smallest and largest relevant inputs?
4. Did you test duplicates, ties, NULL/empty cases and negative values where applicable?
5. Did you remove debug statements and extra output?
6. Did you submit the final saved version?

## Important
These are general online-assessment practices. Follow the exact instructions displayed in your own TCS/HackerRank assessment if they differ.
