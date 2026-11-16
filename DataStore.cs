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

        public const string DefaultScenarioId = "Trading";
        public const string DefaultDifficultyId = "Hard";

        public Dictionary<int, Attribute> Attributes { get; private set; } = [];
        public Dictionary<int, Trait> Traits { get; private set; } = [];
        public Dictionary<int, Activity> Activities { get; private set; } = [];
        public Dictionary<string, Equipment> Equipment { get; private set; } = [];
        public Dictionary<string, Scenario> Scenarios { get; private set; } = [];
        public Dictionary<string, Difficulty> Difficulties { get; private set; } = [];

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
            Scenarios = LoadById<Scenario, string>("Scenarios.json", s => s.Id);
            Difficulties = LoadById<Difficulty, string>("Difficulties.json", d => d.Id);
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

        public void SaveScenarios()
        {
            Save("Scenarios.json", Scenarios.Values);
        }

        public void SaveDifficulties()
        {
            Save("Difficulties.json", Difficulties.Values);
        }

        public void SaveCharacter(string path, Character character)
        {
            WriteJson(path, character);
        }

        public Character LoadCharacter(string path)
        {
            Character character = ReadJson<Character>(path);
            ResolveCharacter(character);
            return character;
        }

        public void SaveTeam(string path, Team team)
        {
            WriteJson(path, team);
        }

        public Team LoadTeam(string path)
        {
            Team team = ReadJson<Team>(path);
            foreach (Character character in team.Characters)
            {
                ResolveCharacter(character);
            }
            return team;
        }

        public void ExportTeamToMod(string path, Team team)
        {
            string templatePath = Path.Combine(dataDirectory, "SAD_CC_CompanionMod", "items.lua");
            string template = File.ReadAllText(templatePath);
            (Scenario scenario, Difficulty difficulty) = ResolveScenario(team);
            string lua = ModExporter.Export(template, team, scenario.GetLootId(difficulty), Attributes, Equipment);

            string tempPath = path + ".tmp";
            File.WriteAllText(tempPath, lua);
            File.Move(tempPath, path, overwrite: true);
        }

        // Teams saved before scenarios existed have no ids, so they fall back to the defaults
        public (Scenario Scenario, Difficulty Difficulty) ResolveScenario(Team team)
        {
            Scenario? scenario = Scenarios.GetValueOrDefault(team.ScenarioId ?? DefaultScenarioId);
            Difficulty? difficulty = Difficulties.GetValueOrDefault(team.DifficultyId ?? DefaultDifficultyId);
            if (scenario is null)
                throw new InvalidDataException($"Unknown scenario '{team.ScenarioId ?? DefaultScenarioId}'.");
            if (difficulty is null)
                throw new InvalidDataException($"Unknown difficulty '{team.DifficultyId ?? DefaultDifficultyId}'.");
            return (scenario, difficulty);
        }

        // Replaces saved trait copies with the loaded base data instances and adds missing attributes
        private void ResolveCharacter(Character character)
        {
            character.Traits = character.Traits
                .Select(t => Traits.TryGetValue(t.Id, out Trait? trait) ? trait : t)
                .ToList();

            foreach (int attributeId in Attributes.Keys)
            {
                if (!character.AttributeValues.Any(a => a.AttributeId == attributeId))
                {
                    character.AttributeValues.Add(new AttributeValue { AttributeId = attributeId, Value = 0 });
                }
            }
        }

        private static T ReadJson<T>(string path) where T : new()
        {
            string json = File.ReadAllText(path);
            try
            {
                return JsonSerializer.Deserialize<T>(json, Options) ?? new T();
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException($"Invalid JSON in '{path}': {ex.Message}", ex);
            }
        }

        private void Save<T>(string fileName, IEnumerable<T> items)
        {
            WriteJson(Path.Combine(dataDirectory, fileName), items.ToList());
        }

        private static void WriteJson<T>(string path, T value)
        {
            string tempPath = path + ".tmp";
            string json = JsonSerializer.Serialize(value, SaveOptions);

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
