# HTTP and JSON basics

API = Application Programming Interface. A client sends an HTTP request to a server and receives a response. A REST API commonly uses JSON.

| Method | Purpose |
|---|---|
| GET | Read |
| POST | Create / submit |
| PUT | Replace |
| PATCH | Partially update |
| DELETE | Delete |

For the public HackerRank REST API skills, concentrate on GET, reading JSON, filtering, sorting and paging.

## URL
Example: https://example.com/products?category=food&page=2
- /products: endpoint
- category=food: query parameter
- page=2: requested page
- & separates query parameters.
- Use Uri.EscapeDataString for user-supplied parameter values.

## HTTP status codes
200 OK; 400 invalid request; 401 authentication required; 403 forbidden; 404 missing; 429 rate limited; 500 server error.
GetStringAsync throws for an unsuccessful HTTP status. Do not silently return a fabricated answer.

## JSON
```json
{
  "page": 1,
  "total_pages": 2,
  "data": [
    {"id": 1, "name": "Pen", "price": 10},
    {"id": 2, "name": "Book", "price": 50}
  ]
}
```

The root is an object, data is an array, and each item is an object. JSON can contain strings, numbers, booleans, null, objects and arrays.

## Read the shape first
- Root object: doc.RootElement.GetProperty("data")
- Root array: doc.RootElement.EnumerateArray()
- String: GetString()
- Integer: GetInt32()
- Larger integer: GetInt64()
- Decimal: GetDecimal()
- Boolean: GetBoolean()

JSON keys are case-sensitive when using GetProperty. If a field is optional, use TryGetProperty and check ValueKind for null.

Serialization: C# object to JSON. Deserialization: JSON to C# object.

## Practice
Given the above response, what is the price of the second item? Answer: 50.
How many records are on this page? Answer: 2.
Does total_pages tell you the number of items? No, it tells you the number of pages.
