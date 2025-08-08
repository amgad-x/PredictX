using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.ML;
using Microsoft.ML.Data;
using WindowsFormsApp1.Models;

namespace YourNamespace.Services
{
    public class PredictionResult
    {
        public float Forecast { get; set; }
        public double RSquared { get; set; }
        public double RMSE { get; set; }
    }

    public class PredictionService
    {
        private readonly string _apiKey;

        public PredictionService(string apiKey)
        {
            _apiKey = apiKey;
        }

        public async Task<PredictionResult> TrainAndPredictAsync(string symbol)
        {
            var prices = await GetOpenClosePricesAsync(symbol, 101);
            if (prices == null || prices.Count < 11)
                return null;

            var dataList = new List<ExtendedStockData>();
            for (int i = 0; i < prices.Count - 10; i++)
            {
                dataList.Add(new ExtendedStockData
                {
                    Open1 = prices[i].Open,
                    Close1 = prices[i].Close,
                    Open2 = prices[i + 1].Open,
                    Close2 = prices[i + 1].Close,
                    Open3 = prices[i + 2].Open,
                    Close3 = prices[i + 2].Close,
                    Open4 = prices[i + 3].Open,
                    Close4 = prices[i + 3].Close,
                    Open5 = prices[i + 4].Open,
                    Close5 = prices[i + 4].Close,
                    Open6 = prices[i + 5].Open,
                    Close6 = prices[i + 5].Close,
                    Open7 = prices[i + 6].Open,
                    Close7 = prices[i + 6].Close,
                    Open8 = prices[i + 7].Open,
                    Close8 = prices[i + 7].Close,
                    Open9 = prices[i + 8].Open,
                    Close9 = prices[i + 8].Close,
                    Open10 = prices[i + 9].Open,
                    Close10 = prices[i + 9].Close,
                    Label = prices[i + 10].Close
                });
            }

            var context = new MLContext();
            var mlData = context.Data.LoadFromEnumerable(dataList);
            var split = context.Data.TrainTestSplit(mlData, testFraction: 0.2);

            var pipeline = context.Transforms.Concatenate("Features",
                nameof(ExtendedStockData.Open1), nameof(ExtendedStockData.Close1),
                nameof(ExtendedStockData.Open2), nameof(ExtendedStockData.Close2),
                nameof(ExtendedStockData.Open3), nameof(ExtendedStockData.Close3),
                nameof(ExtendedStockData.Open4), nameof(ExtendedStockData.Close4),
                nameof(ExtendedStockData.Open5), nameof(ExtendedStockData.Close5),
                nameof(ExtendedStockData.Open6), nameof(ExtendedStockData.Close6),
                nameof(ExtendedStockData.Open7), nameof(ExtendedStockData.Close7),
                nameof(ExtendedStockData.Open8), nameof(ExtendedStockData.Close8),
                nameof(ExtendedStockData.Open9), nameof(ExtendedStockData.Close9),
                nameof(ExtendedStockData.Open10), nameof(ExtendedStockData.Close10)
            ).Append(context.Regression.Trainers.FastTree());

            var model = pipeline.Fit(split.TrainSet);
            var predictions = model.Transform(split.TestSet);
            var metrics = context.Regression.Evaluate(predictions);

            var latest = prices.ToList().GetRange(prices.Count - 11, 10);

            var input = new ExtendedStockData
            {
                Open1 = latest[0].Open,
                Close1 = latest[0].Close,
                Open2 = latest[1].Open,
                Close2 = latest[1].Close,
                Open3 = latest[2].Open,
                Close3 = latest[2].Close,
                Open4 = latest[3].Open,
                Close4 = latest[3].Close,
                Open5 = latest[4].Open,
                Close5 = latest[4].Close,
                Open6 = latest[5].Open,
                Close6 = latest[5].Close,
                Open7 = latest[6].Open,
                Close7 = latest[6].Close,
                Open8 = latest[7].Open,
                Close8 = latest[7].Close,
                Open9 = latest[8].Open,
                Close9 = latest[8].Close,
                Open10 = latest[9].Open,
                Close10 = latest[9].Close,
            };

            var engine = context.Model.CreatePredictionEngine<ExtendedStockData, StockPrediction>(model);
            var prediction = engine.Predict(input);

            return new PredictionResult
            {
                Forecast = prediction.Score,
                RSquared = metrics.RSquared,
                RMSE = metrics.RootMeanSquaredError
            };
        }

        private async Task<List<(float Open, float Close)>> GetOpenClosePricesAsync(string symbol, int numberOfDays)
        {
            var url = $"https://www.alphavantage.co/query?function=TIME_SERIES_DAILY&symbol={symbol}&apikey={_apiKey}";
            using var client = new HttpClient();

            try
            {
                var response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();
                var json = await response.Content.ReadAsStringAsync();

                var doc = JsonDocument.Parse(json);
                if (!doc.RootElement.TryGetProperty("Time Series (Daily)", out JsonElement timeSeries))
                    return null;

                var prices = new List<(float Open, float Close)>();
                foreach (var entry in timeSeries.EnumerateObject())
                {
                    var dayData = entry.Value;
                    if (dayData.TryGetProperty("1. open", out JsonElement openEl) &&
                        dayData.TryGetProperty("4. close", out JsonElement closeEl) &&
                        float.TryParse(openEl.GetString(), NumberStyles.Float, CultureInfo.InvariantCulture, out float openVal) &&
                        float.TryParse(closeEl.GetString(), NumberStyles.Float, CultureInfo.InvariantCulture, out float closeVal))
                    {
                        prices.Add((openVal, closeVal));
                    }
                }

                prices.Reverse(); // Chronologisch sortieren
                return prices;
            }
            catch
            {
                return null;
            }
        }
    }
}

