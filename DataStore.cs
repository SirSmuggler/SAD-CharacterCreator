using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace SAD_Character_Creator
{
    // Loads and saves the base data (Attributes, Traits, Activities and Equipment) as JSON files
    internal class DataStore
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
        public Dictionary<int, Trait> Traits { get; private set; } = [];
        public Dictionary<int, Activity> Activities { get; private set; } = [];
        public Dictionary<string, Equipment> Equipment { get; private set; } = [];

        public DataStore(string? dataDirectory = null)
        {
            this.dataDirectory = dataDirectory ?? Path.Combine(AppContext.BaseDirectory, "data");
        }

        public void LoadAll()
        {
            Attributes = LoadById<Attribute>("Attributes.json", a => a.Id);
            Traits = LoadById<Trait>("Traits.json", p => p.Id);
            Activities = LoadById<Activity>("Activities.json", c => c.Id);
            Equipment = LoadById<Equipment, string>("Equipment.json", e => e.Id);
            Validate();
        }

        public void SaveActivities()
        {
            Validate();
            Save("Activities.json", Activities.Values.OrderBy(c => c.Id));
        }

        public void SaveEquipment()
        {
            Save("Equipment.json", Equipment.Values);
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
            return LoadById<T, int>(fileName, getId);
        }

        private Dictionary<TKey, T> LoadById<T, TKey>(string fileName, Func<T, TKey> getId) where TKey : notnull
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

            var result = new Dictionary<TKey, T>();
            foreach (T item in items)
            {
                TKey id = getId(item);
                if (!result.TryAdd(id, item))
                {
                    throw new InvalidDataException($"Duplicate id {id} in '{path}'.");
                }
            }
            return result;
        }

        // Ensures every id referenced from a Activity points to something that was loaded
        private void Validate()
        {
            foreach (Activity activity in Activities.Values)
            {
                foreach (int traitId in activity.Reward.TraitIds)
                {
                    if (!Traits.ContainsKey(traitId))
                        throw new InvalidDataException($"Activity {activity.Id} rewards unknown Trait id {traitId}.");
                }
                foreach (AttributeValue attributeValue in activity.Reward.AttributeValues)
                {
                    if (!Attributes.ContainsKey(attributeValue.AttributeId))
                        throw new InvalidDataException($"Activity {activity.Id} rewards unknown Attribute id {attributeValue.AttributeId}.");
                }
                foreach (Prerequisite prerequisite in activity.Prerequisites)
                {
                    foreach (int requiredId in prerequisite.RequiredActivityIds)
                    {
                        if (!Activities.ContainsKey(requiredId))
                            throw new InvalidDataException($"Activity {activity.Id} has unknown prerequisite Activity id {requiredId}.");
                    }
                }
            }
        }
    }
}
