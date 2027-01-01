using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

class Employee
{
    public string name { get; set; } = "";
    public int salary { get; set; }
}

class ApiResponse
{
    [JsonPropertyName("total_pages")]
    public int TotalPages { get; set; }
    public List<Employee> data { get; set; } = new List<Employee>();
}

class Program
{
    static void Main()
    {
        string response = @"{
            ""total_pages"":1,
            ""data"":[{""name"":""Amit"",""salary"":40000},
                      {""name"":""Rahul"",""salary"":60000}]
        }";

        ApiResponse result = JsonSerializer.Deserialize<ApiResponse>(response);
        if (result == null)
            return;

        foreach (Employee emp in result.data)
        {
            if (emp.salary > 45000)
                Console.WriteLine(emp.name);
        }
    }
}
// Output: Rahul
// JsonPropertyName maps a JSON key to a differently named C# property.
// A root JSON array would use Deserialize<List<Employee>>(response).
