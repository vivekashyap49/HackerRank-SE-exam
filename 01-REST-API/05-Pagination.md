# Pagination — IMPORTANT

An API may return only a portion of its records per request.

Example (illustrative, not a live endpoint):

Page 1:
```json
{"page":1,"total_pages":2,"data":[{"id":1,"price":10},{"id":2,"price":50}]}
```
Page 2:
```json
{"page":2,"total_pages":2,"data":[{"id":3,"price":80}]}
```

To calculate total price, fetch both pages. Answer = 140, not 60.

## Algorithm
1. Start page = 1, totalPages = 1.
2. GET the URL with the current page.
3. Parse JSON and read total_pages.
4. Traverse data and update the answer.
5. Increment page; repeat until page > totalPages.

## Pseudocode
```text
answer = 0
totalPages = 1
for page = 1 while page <= totalPages
    response = GET(baseUrl + page)
    totalPages = response.total_pages
    for item in response.data
        if condition is true
            update answer
return answer
```

## Common variants
- Count records across pages: counter outside loop.
- Find maximum: maintain best and a found flag; avoid starting at zero if negatives allowed.
- Sort all matching values: collect globally, sort once after all pages.
- Average: keep global sum and count, not average of page averages.
- Ties: apply the exact secondary comparison from the problem.
- Missing data: handle only as described by the contract.
- API with next links: follow next until null; do not assume total_pages exists.
- If API uses zero-based page numbers, adjust the initial page accordingly.
