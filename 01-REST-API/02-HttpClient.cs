using System;
using System.Net.Http;

class Program
{
    static void Main()
    {
        using (HttpClient client = new HttpClient())
        {
            string url = "https://jsonplaceholder.typicode.com/todos/1";
            string response = client.GetStringAsync(url).GetAwaiter().GetResult();

            Console.WriteLine(response);
        }
    }
}

// GetStringAsync sends a GET and reads the response body.
// For exam methods that must be synchronous, GetAwaiter().GetResult() is convenient.
// Prefer await in real asynchronous applications.
