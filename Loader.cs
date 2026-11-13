using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace SAD_Character_Creator
{
    // Loads the Cources and Attributes from files and creates the Cource and Attribute objects
    internal class Loader
    {
        private static readonly JsonSerializerOptions Options = new()
        {
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true
        };

        private static readonly JsonSerializerOptions SaveOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        };

        private readonly string dataDirectory;

        public Dictionary<int, Attribute> Attributes { get; private set; } = [];
        public Dictionary<int, Perq> Perqs { get; private set; } = [];
        public Dictionary<int, Cource> Cources { get; private set; } = [];

        public Loader(string? dataDirectory = null)
        {
            this.dataDirectory = dataDirectory ?? Path.Combine(AppContext.BaseDirectory, "data");
        }

        public void LoadAll()
        {
            Attributes = LoadById<Attribute>("Attributes.json", a => a.Id);
            Perqs = LoadById<Perq>("Perqs.json", p => p.Id);
            Cources = LoadById<Cource>("Cources.json", c => c.Id);
            Validate();
        }

        public void SaveCources()
        {
            Validate();
            Save("Cources.json", Cources.Values.OrderBy(c => c.Id));
        }

        private void Save<T>(string fileName, IEnumerable<T> items)
        {
            string path = Path.Combine(dataDirectory, fileName);
            string tempPath = path + ".tmp";
            string json = JsonSerializer.Serialize(items.ToList(), SaveOptions);

            // Write to a temporary file first so a failed write does not corrupt the existing data
            File.WriteAllText(tempPath, json);
            File.Move(tempPath, path, overwrite: true);
        }

        private Dictionary<int, T> LoadById<T>(string fileName, Func<T, int> getId)
        {
            string path = Path.Combine(dataDirectory, fileName);
            string json = File.ReadAllText(path);

            List<T> items;
            try
            {
                items = JsonSerializer.Deserialize<List<T>>(json, Options) ?? [];
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException($"Invalid JSON in '{path}': {ex.Message}", ex);
            }

            var result = new Dictionary<int, T>();
            foreach (T item in items)
            {
                int id = getId(item);
                if (!result.TryAdd(id, item))
                {
                    throw new InvalidDataException($"Duplicate id {id} in '{path}'.");
                }
            }
            return result;
        }

        // Ensures every id referenced from a Cource points to something that was loaded
        private void Validate()
        {
            foreach (Cource cource in Cources.Values)
            {
                foreach (int perqId in cource.Reward.PerqIds)
                {
                    if (!Perqs.ContainsKey(perqId))
                        throw new InvalidDataException($"Cource {cource.Id} rewards unknown Perq id {perqId}.");
                }
                foreach (AttributeValue attributeValue in cource.Reward.AttributeValues)
                {
                    if (!Attributes.ContainsKey(attributeValue.AttributeId))
                        throw new InvalidDataException($"Cource {cource.Id} rewards unknown Attribute id {attributeValue.AttributeId}.");
                }
                foreach (Prerequisite prerequisite in cource.Prerequisites)
                {
                    foreach (int requiredId in prerequisite.RequiredCourceIds)
                    {
                        if (!Cources.ContainsKey(requiredId))
                            throw new InvalidDataException($"Cource {cource.Id} has unknown prerequisite Cource id {requiredId}.");
                    }
                }
            }
        }
    }
}
