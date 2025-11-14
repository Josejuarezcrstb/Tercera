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
        public static readonly string DefaultDataPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Tercera",
            "data.json");

        private readonly string _filePath;

        private readonly JsonSerializerOptions _opts = new()
            { PropertyNameCaseInsensitive = true, WriteIndented = true };

        public JsonService(string filePath)
        {
            _filePath = filePath;
            Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        }

        public async Task<List<Item>> LoadAsync()
        {
            if (!File.Exists(_filePath)) return new List<Item>();
            using var stream = File.OpenRead(_filePath);
            return await JsonSerializer.DeserializeAsync<List<Item>>(stream, _opts) ?? new List<Item>();
        }

        public async Task SaveAsync(IEnumerable<Item> items)
        {
            using var stream = File.Create(_filePath);
            await JsonSerializer.SerializeAsync(stream, items, _opts);
        }
    }
}