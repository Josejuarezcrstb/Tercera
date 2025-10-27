using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Tercera.Model
{
    public class JsonService
    {
        public static readonly string DefaultDataPath = @"C:\Users\j0s3j\source\repos\Tercera\data.json";

        private readonly string _filePath;

        private readonly JsonSerializerOptions _opts = new()
            { PropertyNameCaseInsensitive = true, WriteIndented = true };

        public JsonService(string filePath) => _filePath = filePath;

        public async Task<List<Item>> LoadAsync()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
            if (!File.Exists(_filePath)) return new List<Item>();
            using var stream = File.OpenRead(_filePath);
            return await JsonSerializer.DeserializeAsync<List<Item>>(stream, _opts) ?? new List<Item>();
        }

        public async Task SaveAsync(List<Item> items)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
            using var stream = File.Create(_filePath);
            await JsonSerializer.SerializeAsync(stream, items, _opts);
        }
    }
}