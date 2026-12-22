
using System;
using System.IO;
using System.Text.Json;

namespace CurrencyConverter
{
    public class JsonDataService
    {

        public ExchangeRate LoadRates(string fileName)
        {
            string path = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Data",
                fileName
            );

            string json = File.ReadAllText(path);

            JsonSerializerOptions options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            ExchangeRate data = JsonSerializer.Deserialize<ExchangeRate>(json, options);

            return data;
        }

    }
}
