using System;
using System.Net.Http;
using System.Text.Json;

class Program
{
    // Offline fixtures make the exercise reproducible.
    static string GetPage(int page)
    {
        if (page == 1)
            return @"{""total_pages"":2,""data"":[{""name"":""Pen"",""price"":10},{""name"":""Book"",""price"":50}]}";
        if (page == 2)
            return @"{""total_pages"":2,""data"":[{""name"":""Bag"",""price"":80}]}";
        throw new ArgumentOutOfRangeException(nameof(page));
    }

    static long TotalPrice(Func<int, string> fetchPage, int minPrice)
    {
        long total = 0;
        int totalPages = 1;
        for (int page = 1; page <= totalPages; page++)
        {
            string response = fetchPage(page);
            using (JsonDocument doc = JsonDocument.Parse(response))
            {
                totalPages = doc.RootElement.GetProperty("total_pages").GetInt32();
                foreach (JsonElement item in doc.RootElement.GetProperty("data").EnumerateArray())
                {
                    int price = item.GetProperty("price").GetInt32();
                    if (price >= minPrice)
                        total += price;
                }
            }
        }
        return total;
    }

    // Use when the problem gives a real URL ending with "?page=" or "&page=".
    static long TotalPriceFromApi(string urlPrefix, int minPrice)
    {
        using (HttpClient client = new HttpClient())
        {
            return TotalPrice(
                page => client.GetStringAsync(urlPrefix + page).GetAwaiter().GetResult(),
                minPrice);
        }
    }

    static void Main()
    {
        Console.WriteLine(TotalPrice(GetPage, 50));
        Console.WriteLine(TotalPrice(GetPage, 0));
        Console.WriteLine(TotalPrice(GetPage, 100));
    }
}
// Expected: 130, 140, 0 on separate lines.
