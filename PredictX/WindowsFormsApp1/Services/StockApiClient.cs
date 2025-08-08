using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System;
using System.Linq;
using WindowsFormsApp1.Models;

public class StockApiClient
{
    private readonly HttpClient client = new HttpClient();
    private readonly string apiKey;

    public StockApiClient(string apiKey)
    {
        this.apiKey = apiKey;
    }

    public async Task<string?> GetCurrentPriceAsync(string symbol)
    {
        string url = $"https://www.alphavantage.co/query?function=GLOBAL_QUOTE&symbol={symbol}&apikey={apiKey}";
        string json = await client.GetStringAsync(url);
        JObject obj = JObject.Parse(json);
        return obj["Global Quote"]?["05. price"]?.ToString();
    }

    public async Task<List<Candle>> GetHistoricalCandlesAsync(string symbol)
    {
        string url = $"https://www.alphavantage.co/query?function=TIME_SERIES_DAILY&symbol={symbol}&outputsize=compact&apikey={apiKey}";
        string json = await client.GetStringAsync(url);
        JObject obj = JObject.Parse(json);

        var list = new List<Candle>();

        if (obj["Time Series (Daily)"] is JObject data)
        {
            foreach (var entry in data.Properties())
            {
                var date = DateTime.Parse(entry.Name);
                var item = entry.Value;

                list.Add(new Candle
                {
                    Date = date,
                    Open = double.Parse(item["1. open"].ToString()),
                    High = double.Parse(item["2. high"].ToString()),
                    Low = double.Parse(item["3. low"].ToString()),
                    Close = double.Parse(item["4. close"].ToString())
                });
            }
        }

        return list
        .Where(c => c.Date >= DateTime.Today.AddYears(-1))
        .OrderBy(c => c.Date)
        .ToList();
    }
}
