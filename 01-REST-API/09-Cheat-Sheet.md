# REST API quick revision

## Minimal synchronous method template (modern .NET)
Add the imports to the supplied stub if allowed. Keep its method name and return type. This illustrative method assumes 1-based pages and a total_pages field.

```csharp
using System;
using System.Net.Http;
using System.Text.Json;

// Place this method inside the provided Result class.
public static int CountMatches(string baseUrl, int minimum)
{
    using (HttpClient client = new HttpClient())
    {
        int count = 0;
        int totalPages = 1;
        for (int page = 1; page <= totalPages; page++)
        {
            // baseUrl already includes ?page= or &page=
            string json = client.GetStringAsync(baseUrl + page)
                                .GetAwaiter().GetResult();
            using (JsonDocument doc = JsonDocument.Parse(json))
            {
                totalPages = doc.RootElement.GetProperty("total_pages").GetInt32();
                foreach (JsonElement item in doc.RootElement.GetProperty("data").EnumerateArray())
                {
                    if (item.GetProperty("salary").GetInt32() >= minimum)
                        count++;
                }
            }
        }
        return count;
    }
}
```

If Newtonsoft.Json is already supported by the assessment, JObject.Parse(json), root["data"] and (int)item["salary"] are alternatives. Do not assume an external package can be installed during the test.

## Exam checklist
- Read the API URL and response structure.
- Preserve the supplied signature and return type.
- Encode text query parameters; use the right page index.
- Read every page; process every matching record.
- Avoid integer overflow; use decimal for monetary fractions when required.
- Test empty result, equal threshold, ties, null fields if allowed, and last page.
- Avoid debug prints and hardcoded sample results.
- Check rounding, case sensitivity and exact sort order.
- If the language/runtime does not support a library, inspect provided imports and permitted libraries.
