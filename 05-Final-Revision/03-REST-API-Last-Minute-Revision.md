# REST API Last-Minute Revision

## 1. HTTP essentials

| Method | Common purpose |
|---|---|
| GET | Retrieve data |
| POST | Create or submit data |
| PUT | Replace a resource |
| PATCH | Partially update a resource |
| DELETE | Delete a resource |

Common response status codes:
- 200 OK — request succeeded.
- 201 Created — resource created.
- 204 No Content — succeeded with no response body.
- 400 Bad Request — invalid request.
- 401 Unauthorized — authentication is missing or invalid.
- 403 Forbidden — caller is not allowed.
- 404 Not Found — resource does not exist.
- 500 Internal Server Error — server-side failure.

## 2. JSON essentials

JSON object:
```json
{"id":10,"name":"Asha","active":true}
```

JSON array:
```json
{"total_pages":2,"data":[{"id":10},{"id":11}]}
```

With `System.Text.Json`:

```csharp
using System.Text.Json;

using (JsonDocument doc = JsonDocument.Parse(json))
{
    JsonElement root = doc.RootElement;

    int totalPages = root.GetProperty("total_pages").GetInt32();

    foreach (JsonElement item in root.GetProperty("data").EnumerateArray())
    {
        int id = item.GetProperty("id").GetInt32();
        string name = item.GetProperty("name").GetString();
        bool active = item.GetProperty("active").GetBoolean();
    }
}
```

Use the correct getter for the JSON value type: GetInt32, GetInt64, GetDecimal, GetDouble, GetString or GetBoolean. Do not assume a number is always an integer.

## 3. Pagination pattern

A common response has `total_pages` and `data`. The loop must visit all pages:

```csharp
int totalPages = 1;

for (int page = 1; page <= totalPages; page++)
{
    string json = FetchPage(page);

    using (JsonDocument doc = JsonDocument.Parse(json))
    {
        JsonElement root = doc.RootElement;
        totalPages = root.GetProperty("total_pages").GetInt32();

        foreach (JsonElement item in root.GetProperty("data").EnumerateArray())
        {
            // Apply the required filter and update the result.
        }
    }
}
```

This pattern assumes the API uses 1-based page numbering and provides `total_pages`. Always follow the actual API response and supplied starter code.

## 4. Filter carefully

Suppose the requirement says:
- status must equal `"DELIVERED"`;
- active must be true;
- amount must be at least 1000.

The condition is:

```csharp
if (status == "DELIVERED" && active && amount >= 1000)
{
    count++;
    total += amount;
}
```

Do not replace AND with OR. Boundary words matter:
- at least 10 → `>= 10`
- greater than 10 → `> 10`
- at most 10 → `<= 10`
- less than 10 → `< 10`

## 5. HttpClient reminders

When a real endpoint is provided, use the request helper or client provided by the assessment. A basic modern .NET example is:

```csharp
using System.Net.Http;

using (HttpClient client = new HttpClient())
{
    string json = client.GetStringAsync(url).GetAwaiter().GetResult();
}
```

If the platform gives an asynchronous method, use its required async signature instead of blocking. Do not invent endpoint URLs, authentication headers or query parameters.

## 6. Common mistakes
- Processing only page 1.
- Starting at page 0 when the API expects page 1.
- Reading a JSON number using the wrong type.
- Filtering on only one of several required conditions.
- Confusing a missing property with a property whose value is null.
- Forgetting empty arrays.
- Using a sample response as the final answer instead of computing the result.
- Adding NuGet dependencies that are not available in the assessment environment.
