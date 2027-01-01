using System;
using System.Text.Json;

class Program
{
    static void Main()
    {
        string response = @"{
            ""data"": [
                {""name"":""Amit"", ""salary"":40000},
                {""name"":""Rahul"", ""salary"":60000},
                {""name"":""Vivek"", ""salary"":50000}
            ]
        }";

        using (JsonDocument doc = JsonDocument.Parse(response))
        {
            JsonElement data = doc.RootElement.GetProperty("data");
            int count = 0;
            long total = 0;
            foreach (JsonElement emp in data.EnumerateArray())
            {
                string name = emp.GetProperty("name").GetString();
                int salary = emp.GetProperty("salary").GetInt32();
                total += salary;
                if (salary >= 50000)
                {
                    Console.WriteLine(name);
                    count++;
                }
            }
            Console.WriteLine(count);
            Console.WriteLine(total);
        }
    }
}
// Output:
// Rahul
// Vivek
// 2
// 150000
