using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace SAD_Character_Creator
{
    // Loads and saves the base data (Attributes, Traits, Activities and Equipment) as JSON files
    public class DataStore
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
        public Dictionary<int, GameEvent> Events { get; private set; } = [];
        public Dictionary<string, Food> Foods { get; private set; } = [];
        public Dictionary<string, RelaxationActivity> RelaxationActivities { get; private set; } = [];

        public DataStore(string? dataDirectory = null)
        {
            this.dataDirectory = dataDirectory ?? Path.Combine(AppContext.BaseDirectory, "data");
        }

        // Names of the base data files, in the order they are loaded
        public static readonly string[] DataFileNames =
        [
            "Attributes.json", "Traits.json", "Activities.json", "Equipment.json", "Scenarios.json",
            "Difficulties.json", "Events.json", "Foods.json", "RelaxationActivities.json"
        ];

        public void LoadAll()
        {
            LoadAll(fileName => File.ReadAllText(Path.Combine(dataDirectory, fileName)));
        }

        // Loads the base data from JSON text returned by readFile for each name in DataFileNames
        public void LoadAll(Func<string, string> readFile)
        {
            Attributes = LoadById<Attribute>(readFile, "Attributes.json", a => a.Id);
            Traits = LoadById<Trait>(readFile, "Traits.json", p => p.Id);
            Activities = LoadById<Activity>(readFile, "Activities.json", c => c.Id);
            Equipment = LoadById<Equipment, string>(readFile, "Equipment.json", e => e.Id);
            Scenarios = LoadById<Scenario, string>(readFile, "Scenarios.json", s => s.Id);
            Difficulties = LoadById<Difficulty, string>(readFile, "Difficulties.json", d => d.Id);
            Events = LoadById<GameEvent>(readFile, "Events.json", e => e.Id);
            Foods = LoadById<Food, string>(readFile, "Foods.json", f => f.Id);
            RelaxationActivities = LoadById<RelaxationActivity, string>(readFile, "RelaxationActivities.json", r => r.Id);
            Validate();
        }

        public void SaveEvents()
        {
            Validate();
            Save("Events.json", Events.Values.OrderBy(e => e.Id));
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
            return ResolveTeam(ReadJson<Team>(path));
        }

        public static string SerializeTeam(Team team)
        {
            return JsonSerializer.Serialize(team, SaveOptions);
        }

        public Team DeserializeTeam(string json)
        {
            return ResolveTeam(Deserialize<Team>(json, "team"));
        }

        private Team ResolveTeam(Team team)
        {
            foreach (Character character in team.Characters)
            {
                ResolveCharacter(character);
            }
            return team;
        }

        // Creates a complete mod folder named after the mod, containing metadata.lua and items.lua
        public void ExportTeamToMod(string parentPath, string modName, Team team, IReadOnlyDictionary<Guid, List<string>> clothing)
        {
            string templateDirectory = Path.Combine(dataDirectory, "SAD_CC_CompanionMod");
            string itemsTemplate = File.ReadAllText(Path.Combine(templateDirectory, "items.lua"));
            string metadataTemplate = File.ReadAllText(Path.Combine(templateDirectory, "metadata.lua"));
            (string metadata, string items) = BuildMod(modName, team, clothing, itemsTemplate, metadataTemplate);

            string modPath = Path.Combine(parentPath, modName);
            Directory.CreateDirectory(modPath);
            WriteFileAtomic(Path.Combine(modPath, "metadata.lua"), metadata);
            WriteFileAtomic(Path.Combine(modPath, "items.lua"), items);
        }

        // Builds the content of metadata.lua and items.lua from the template mod files
        public (string Metadata, string Items) BuildMod(string modName, Team team, IReadOnlyDictionary<Guid, List<string>> clothing,
            string itemsTemplate, string metadataTemplate)
        {
            if (!ModExporter.IsValidModName(modName))
                throw new InvalidDataException($"Invalid mod name '{modName}'.");

            (Scenario scenario, Difficulty difficulty) = ResolveScenario(team);
            string items = ModExporter.Export(itemsTemplate, team, scenario.GetLootId(difficulty), Attributes, Equipment, clothing);

            string description = $"Scenario: {scenario.Name}\nDifficulty: {difficulty.Name}\nMembers: {string.Join(", ", team.Characters.Select(c => c.FullName))}";
            string metadata = ModExporter.ExportMetadata(metadataTemplate, modName, description);
            return (metadata, items);
        }

        private static void WriteFileAtomic(string path, string content)
        {
            string tempPath = path + ".tmp";
            File.WriteAllText(tempPath, content);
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
            return Deserialize<T>(File.ReadAllText(path), path);
        }

        private static T Deserialize<T>(string json, string source) where T : new()
        {
            try
            {
                return JsonSerializer.Deserialize<T>(json, Options) ?? new T();
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException($"Invalid JSON in '{source}': {ex.Message}", ex);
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

        private static Dictionary<int, T> LoadById<T>(Func<string, string> readFile, string fileName, Func<T, int> getId)
        {
            return LoadById<T, int>(readFile, fileName, getId);
        }

        private static Dictionary<TKey, T> LoadById<T, TKey>(Func<string, string> readFile, string path, Func<T, TKey> getId) where TKey : notnull
        {
            string json = readFile(path);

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

            foreach (GameEvent gameEvent in Events.Values)
            {
                if (gameEvent.Options.Count == 0)
                    throw new InvalidDataException($"Event {gameEvent.Id} has no options.");

                List<(int? AttributeId, int? TraitId, string? EquipmentId)> references =
                [
                    (gameEvent.Target.AttributeId, gameEvent.Target.TraitId, null),
                    .. gameEvent.Conditions.Select(c => (c.AttributeId, c.TraitId, (string?)null)),
                    .. gameEvent.Options.SelectMany(o => o.Effects).Select(f => (f.AttributeId, f.TraitId, f.EquipmentId))
                ];
                foreach ((int? attributeId, int? traitId, string? equipmentId) in references)
                {
                    if (attributeId is int a && a != EventEffect.RandomAttribute && !Attributes.ContainsKey(a))
                        throw new InvalidDataException($"Event {gameEvent.Id} references unknown Attribute id {a}.");
                    if (traitId is int t && !Traits.ContainsKey(t))
                        throw new InvalidDataException($"Event {gameEvent.Id} references unknown Trait id {t}.");
                    if (!string.IsNullOrEmpty(equipmentId) && !Equipment.ContainsKey(equipmentId))
                        throw new InvalidDataException($"Event {gameEvent.Id} references unknown Equipment id '{equipmentId}'.");
                }
                foreach (string foodId in gameEvent.Options.SelectMany(o => o.Effects).Select(f => f.FoodId).OfType<string>())
                {
                    if (foodId.Length > 0 && foodId != EventEffect.UserSelectsFood && foodId != EventEffect.RandomFood && !Foods.ContainsKey(foodId))
                        throw new InvalidDataException($"Event {gameEvent.Id} references unknown Food id '{foodId}'.");
                }
                foreach (string relaxationId in gameEvent.Options.SelectMany(o => o.Effects).Select(f => f.RelaxationId).OfType<string>())
                {
                    if (relaxationId.Length > 0 && relaxationId != EventEffect.UserSelectsRelaxation && relaxationId != EventEffect.RandomRelaxation && !RelaxationActivities.ContainsKey(relaxationId))
                        throw new InvalidDataException($"Event {gameEvent.Id} references unknown Relaxation activity id '{relaxationId}'.");
                }
            }
        }
    }
}
