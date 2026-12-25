using FoodExpress.Core.Interfaces;
using FoodExpress.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FoodExpress.Infrastructure.Repositories
{
    public class PromocodeRepository : IPromocodeRepository
    {
        private readonly string _path = @"C:\Users\Home\source\repos\FoodExpress.UI\FoodExpress.Infrastructure\Data\Promocodes.json";


        private static readonly JsonSerializerOptions Options = new()
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        };

        public List<Promocode> GetAll()
        {
            if (!File.Exists(_path))
                return new List<Promocode>();

            try
            {
                string json = File.ReadAllText(_path);
                return JsonSerializer.Deserialize<List<Promocode>>(json, Options) ?? new List<Promocode>();
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"PromoCodes.json is corrupted: {ex.Message}");
                return new List<Promocode>();
            }
        }
    }
}