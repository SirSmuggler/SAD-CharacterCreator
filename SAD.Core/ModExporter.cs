using System.Text;
using System.Text.RegularExpressions;

namespace SAD_Character_Creator
{
    // Builds a companion mod items.lua for a team, using the placeholders in the template mod file
    public static class ModExporter
    {
        private const int MaxSkillValue = 10;
        private const int MoneyMultiplier = 1000;

        // Placeholder selection weights. The portrait matters most, so age outweighs build.
        private const double AgeWeight = 1.0;
        private const double BmiWeight = 0.5;
        private const double ReusePenalty = 1000;
        private const string StringPattern = "\"(?:[^\"\\\\]|\\\\.)*\"|'(?:[^'\\\\]|\\\\.)*'";

        public const int MaxModNameLength = 50;
        private static readonly Regex ModNamePattern = new("^[A-Za-z0-9_]+$");

        public static bool IsValidModName(string name) =>
            name.Length is > 0 and <= MaxModNameLength && ModNamePattern.IsMatch(name);

        // Replaces the title and description in the template metadata.lua, the rest is copied as is
        public static string ExportMetadata(string template, string title, string description)
        {
            string result = ReplaceMetadataValue(template, "title", title);
            result = ReplaceMetadataValue(result, "description", description);
            return ReplaceSavedTimestamp(result, DateTimeOffset.UtcNow);
        }

        // 'saved' is a Unix timestamp (seconds since 1970-01-01 UTC)
        private static string ReplaceSavedTimestamp(string template, DateTimeOffset saved)
        {
            Regex pattern = new(@"('saved',\s*)\d+");
            if (!pattern.IsMatch(template))
                throw new InvalidDataException("The mod metadata template contains no 'saved'.");
            return pattern.Replace(template, m => m.Groups[1].Value + saved.ToUnixTimeSeconds(), 1);
        }

        private static string ReplaceMetadataValue(string template, string key, string value)
        {
            Regex pattern = new($"('{key}',\\s*)(?:{StringPattern})");
            if (!pattern.IsMatch(template))
                throw new InvalidDataException($"The mod metadata template contains no '{key}'.");
            string escaped = "\"" + value.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", "").Replace("\n", "\\n") + "\"";
            return pattern.Replace(template, m => m.Groups[1].Value + escaped, 1);
        }

        public static string Export(string template, Team team, string lootId, IReadOnlyDictionary<int, Attribute> attributes,
            IReadOnlyDictionary<string, Equipment> equipment, IReadOnlyDictionary<Guid, List<string>> clothing)
        {
            template = template.Replace("\r\n", "\n");
            List<string> blocks = SplitBlocks(template);

            List<string> placeholders = blocks.Where(b => b.StartsWith("PlaceObj('ModItemCharacterDef'")).ToList();
            List<string> traitBlocks = blocks.Where(b => b.StartsWith("PlaceObj('ModItemTrait'")).ToList();

            if (placeholders.Count == 0)
                throw new InvalidDataException("The mod template contains no placeholder characters.");

            Dictionary<Gender, List<Placeholder>> placeholdersByGender = placeholders
                .Select(ParsePlaceholder)
                .GroupBy(p => p.Gender)
                .ToDictionary(g => g.Key, g => g.ToList());
            foreach (Gender gender in team.Characters.Select(c => c.Gender).Distinct())
            {
                if (!placeholdersByGender.ContainsKey(gender))
                    throw new InvalidDataException($"The mod template contains no {gender.ToString().ToLower()} placeholder characters.");
            }

            StringBuilder result = new();
            result.Append("return {\n");

            HashSet<string> usedIds = [];
            HashSet<string> usedTraitIds = [];
            Dictionary<Placeholder, int> timesUsed = [];
            // Ids are created up front so relations can reference members exported later
            Dictionary<Guid, string> characterIds = team.Characters.ToDictionary(c => c.Id, c => CreateCharacterId(c.FirstName + c.LastName, usedIds));
            foreach (Character character in team.Characters)
            {
                string id = characterIds[character.Id];
                foreach (Trait trait in character.Traits)
                {
                    usedTraitIds.Add(TraitId(trait));
                }

                Placeholder placeholder = SelectPlaceholder(placeholdersByGender[character.Gender], character, timesUsed);
                timesUsed[placeholder] = timesUsed.GetValueOrDefault(placeholder) + 1;
                result.Append(BuildCharacter(placeholder.Block, id, character, attributes, characterIds,
                    clothing.GetValueOrDefault(character.Id) ?? [])).Append('\n');
            }

            result.Append(BuildLoot(lootId, team, equipment, clothing)).Append('\n');

            foreach (string traitBlock in traitBlocks)
            {
                string? traitId = BlockId(traitBlock);
                if (traitId is not null && usedTraitIds.Contains(traitId))
                {
                    result.Append(traitBlock).Append('\n');
                }
            }

            result.Append("}\n");
            return result.ToString();
        }

        private static string? BlockId(string block)
        {
            Match match = Regex.Match(block, "(?m)^\\tid = \"(.*?)\",$");
            return match.Success ? match.Groups[1].Value : null;
        }

        private sealed record Placeholder(string Block, Gender Gender, int? Age, int? HeightCm, int? WeightKg);

        // The game stores height in millimeters and weight in grams
        private static Placeholder ParsePlaceholder(string block)
        {
            int? height = ReadInt(block, "Height");
            int? weight = ReadInt(block, "Weight");
            return new Placeholder(block, PlaceholderGender(block), ReadInt(block, "Age"), height / 10, weight / 1000);
        }

        private static int? ReadInt(string block, string name)
        {
            Match match = Regex.Match(block, $"(?m)^\\t{name} = (\\d+),$");
            return match.Success ? int.Parse(match.Groups[1].Value) : null;
        }

        // Lowest score wins; ties go to the placeholder listed first in the template
        private static Placeholder SelectPlaceholder(List<Placeholder> candidates, Character character, Dictionary<Placeholder, int> timesUsed)
        {
            return candidates.MinBy(p => PlaceholderScore(p, character) + timesUsed.GetValueOrDefault(p) * ReusePenalty)!;
        }

        private static double PlaceholderScore(Placeholder placeholder, Character character)
        {
            return AgeScore(placeholder, character) + BmiScore(placeholder, character);
        }

        private static double AgeScore(Placeholder placeholder, Character character)
        {
            if (placeholder.Age is not int age)
                return 0;
            return AgeWeight * Math.Abs(age - character.Age);
        }

        // Unknown measurements do not count as a mismatch
        private static double BmiScore(Placeholder placeholder, Character character)
        {
            double? placeholderBmi = Bmi(placeholder.HeightCm ?? 0, placeholder.WeightKg ?? 0);
            double? characterBmi = Bmi(character.Height, character.Weight);
            if (placeholderBmi is null || characterBmi is null)
                return 0;
            return BmiWeight * Math.Abs(placeholderBmi.Value - characterBmi.Value);
        }

        private static double? Bmi(int heightCm, int weightKg)
        {
            if (heightCm <= 0 || weightKg <= 0)
                return null;
            double meters = heightCm / 100.0;
            return weightKg / (meters * meters);
        }

        // Female placeholders may only define PerceivedGender, so that is checked first
        private static Gender PlaceholderGender(string block)
        {
            Match match = Regex.Match(block, "(?m)^\\tPerceivedGender = \"(.*?)\",$");
            if (!match.Success)
            {
                match = Regex.Match(block, "(?m)^\\tGender = \"(.*?)\",$");
            }
            return match.Success && Enum.TryParse(match.Groups[1].Value, out Gender gender) ? gender : Gender.Male;
        }

        // Splits the top level
        private static List<string> SplitBlocks(string template)
        {
            List<string> blocks = [];
            int depth = 0;
            int start = -1;
            int i = 0;
            while (i < template.Length)
            {
                char c = template[i];
                if (c == '"' || c == '\'')
                {
                    i = SkipString(template, i);
                    continue;
                }
                if (c == '-' && i + 3 < template.Length && template.AsSpan(i, 4).SequenceEqual("--[["))
                {
                    int end = template.IndexOf("]]", i + 4, StringComparison.Ordinal);
                    i = end < 0 ? template.Length : end + 2;
                    continue;
                }
                if (c == '(')
                {
                    if (depth == 0 && i >= 8 && template.AsSpan(i - 8, 8).SequenceEqual("PlaceObj"))
                    {
                        start = i - 8;
                    }
                    depth++;
                }
                else if (c == ')')
                {
                    depth--;
                    if (depth == 0 && start >= 0)
                    {
                        int end = i + 1;
                        if (end < template.Length && template[end] == ',')
                        {
                            end++;
                        }
                        blocks.Add(template[start..end]);
                        start = -1;
                    }
                }
                i++;
            }
            return blocks;
        }

        private static int SkipString(string text, int start)
        {
            char quote = text[start];
            int i = start + 1;
            while (i < text.Length && text[i] != quote)
            {
                i += text[i] == '\\' ? 2 : 1;
            }
            return i + 1;
        }

        private static string BuildCharacter(string placeholder, string id, Character character,
            IReadOnlyDictionary<int, Attribute> attributes, IReadOnlyDictionary<Guid, string> characterIds, List<string> clothing)
        {
            string block = placeholder;

            block = Regex.Replace(block, "(?m)^\\tid = \".*?\",$", $"\tid = \"{id}\",");
            block = ReplaceBodyMeasurements(block, character);
            block = Regex.Replace(block, "(?m)^\\tAge = \\d+,$", $"\tAge = {character.Age},");
            block = Regex.Replace(block, "(?m)^\\t(Gender|PerceivedGender) = \".*?\",$", m => $"\t{m.Groups[1].Value} = \"{character.Gender}\",");
            block = Regex.Replace(block, "(?m)^\\tLastName = T\\(.*\\),\\n", "");
            block = Regex.Replace(block, $"(?m)^(\\tFirstName = T\\(.*\\),\\n)",
                m => m.Groups[1].Value + $"\tLastName = T(0, --[[ModItemCharacterDef {id} LastName]] \"\"),\n");

            // Without a generated headline the placeholder's headline is kept
            string? headline = HeadlineGenerator.Generate(character, attributes);
            if (headline is not null)
            {
                block = Regex.Replace(block, "(?m)^\\tHeadline = T\\(.*\\),\\n", "");
                block = Regex.Replace(block, "(?m)^(\\tFirstName = T\\(.*\\),\\n)",
                    m => m.Groups[1].Value + $"\tHeadline = T(0, --[[ModItemCharacterDef {id} Headline]] \"\"),\n");
            }

            // Give every translated text a new id so copies of the same placeholder do not collide
            block = Regex.Replace(block,
                $"(?m)^\\t(\\w+) = T\\(\\d+, --\\[\\[ModItemCharacterDef \\S+ (\\w+)\\]\\] ({StringPattern})\\),$",
                m =>
                {
                    string field = m.Groups[1].Value;
                    string text = field switch
                    {
                        "FirstName" => LuaString(character.FirstName),
                        "LastName" => LuaString(character.LastName),
                        "Bio" => LuaString(character.Description),
                        "Headline" when headline is not null => LuaString(headline),
                        _ => m.Groups[3].Value
                    };
                    return $"\t{field} = T({NewTextId()}, --[[ModItemCharacterDef {id} {m.Groups[2].Value}]] {text}),";
                });

            block = ReplaceTable(block, "Equipment", clothing.Select(c => $"{LuaString(c)},").ToList());
            List<string> relations = character.Relations
                .Where(r => characterIds.ContainsKey(r.CharacterId))
                .Select(r => "PlaceObj('CharacterRelationship', {\n"
                    + $"\t\t\tCharacter = {LuaString(characterIds[r.CharacterId])},\n"
                    + $"\t\t\tOpinion = {r.Opinion},\n"
                    + $"\t\t\tRelationship = {LuaString(r.Relationship)},\n"
                    + "\t\t}),")
                .ToList();
            block = relations.Count > 0
                ? ReplaceTable(block, "Relationships", relations)
                : Regex.Replace(block, "(?ms)^\\tRelationships = \\{.*?^\\t\\},\\n", "");

            List<string> skills = character.AttributeValues
                .Where(a => a.Value > 0 && attributes.ContainsKey(a.AttributeId))
                .Select(a => (Name: attributes[a.AttributeId].Name.Replace(" ", ""), Value: Math.Min(a.Value, MaxSkillValue)))
                .OrderBy(s => s.Name, StringComparer.Ordinal)
                .Select(s => $"{s.Name} = {s.Value},")
                .ToList();
            block = ReplaceTable(block, "Skills", skills);

            List<string> inclinations = character.AttributeValues
                .Where(a => a.Inclination is not null && attributes.ContainsKey(a.AttributeId))
                .Select(a => (Name: attributes[a.AttributeId].Name.Replace(" ", ""), Inclination: a.Inclination))
                .OrderBy(s => s.Name, StringComparer.Ordinal)
                .Select(s => $"{s.Name} = \"{s.Inclination}\",")
                .ToList();
            block = inclinations.Count > 0
                ? ReplaceTable(block, "SkillInclinations", inclinations)
                : Regex.Replace(block, "(?ms)^\\tSkillInclinations = \\{.*?^\\t\\},\\n", "");

            List<string> traits = character.Traits.Select(t => $"{LuaString(TraitId(t))},").ToList();
            block = ReplaceTable(block, "Traits", traits);

            List<string> foods = character.FavoriteFoodIds.Distinct().Select(f => $"{LuaString(f)},").ToList();
            block = foods.Count > 0
                ? ReplaceTable(block, "FavoriteFood", foods)
                : Regex.Replace(block, "(?ms)^\\tFavoriteFood = \\{.*?^\\t\\},\\n", "");

            List<string> relaxations = character.FavoriteRelaxationIds.Distinct().Select(r => $"{LuaString(r)},").ToList();
            block = relaxations.Count > 0
                ? ReplaceTable(block, "FavoriteRelaxation", relaxations)
                : Regex.Replace(block, "(?ms)^\\tFavoriteRelaxation = \\{.*?^\\t\\},\\n", "");

            return block;
        }

        // The game stores height in millimeters and weights in grams.
        // Placeholder values are kept for characters that have not stated their measurements yet.
        private static string ReplaceBodyMeasurements(string block, Character character)
        {
            if (character.Height <= 0 || character.Weight <= 0)
            {
                return block;
            }

            block = Regex.Replace(block, "(?m)^\\t(Height|Weight|IdealWeight) = \\d+,\\n", "");
            string measurements = $"\tHeight = {character.Height * 10},\n"
                + $"\tWeight = {character.Weight * 1000},\n"
                + $"\tIdealWeight = {IdealWeightGrams(character)},\n";
            return Regex.Replace(block, "(?m)^(\\tid = \".*?\",\\n)", m => m.Groups[1].Value + measurements);
        }

        // Rudimentary estimate based on the Devine formula with a small increase for age
        private static int IdealWeightGrams(Character character)
        {
            double baseKg = character.Gender == Gender.Female ? 45.5 : 50.0;
            double kg = baseKg + 0.91 * (character.Height - 152.4);
            kg += Math.Clamp(character.Age - 25, 0, 40) * 0.1;
            kg = Math.Max(kg, 35.0);
            return (int)Math.Round(kg) * 1000;
        }

        private static string ReplaceTable(string block, string name, List<string> lines)
        {
            string replacement = lines.Count == 0
                ? $"\t{name} = {{}},"
                : $"\t{name} = {{\n" + string.Concat(lines.Select(l => $"\t\t{l}\n")) + "\t},";

            Regex table = new($"(?ms)^\\t{name} = \\{{.*?^\\t\\}},");
            if (table.IsMatch(block))
            {
                return table.Replace(block, replacement.Replace("$", "$$"), 1);
            }

            // Insert before the id line if the placeholder lacks the table
            return Regex.Replace(block, "(?m)^\\tid = ", m => replacement + "\n" + m.Value);
        }

        private static string BuildLoot(string lootId, Team team, IReadOnlyDictionary<string, Equipment> equipment,
            IReadOnlyDictionary<Guid, List<string>> clothing)
        {
            Dictionary<string, int> handedOut = clothing.Values.SelectMany(c => c)
                .GroupBy(c => c)
                .ToDictionary(g => g.Key, g => g.Count());
            StringBuilder result = new("PlaceObj('ModItemLootDef', {\n");
            result.Append("\tgroup = \"Initial\",\n");
            result.Append($"\tid = {LuaString(lootId)},\n");
            result.Append("\tloot = \"all\",\n");
            foreach (EquipmentStack original in team.Equipment.Where(s => s.Quantity > 0))
            {
                int given = Math.Min(handedOut.GetValueOrDefault(original.EquipmentId), original.Quantity);
                handedOut[original.EquipmentId] = handedOut.GetValueOrDefault(original.EquipmentId) - given;
                EquipmentStack stack = new() { EquipmentId = original.EquipmentId, Quantity = original.Quantity - given };
                if (stack.Quantity <= 0)
                {
                    continue;
                }
                int multiplier = equipment.TryGetValue(stack.EquipmentId, out Equipment? item) ? item.Multiplier : 0;
                if (multiplier > 0)
                {
                    AppendLootEntry(result, stack.EquipmentId, (long)stack.Quantity * multiplier);
                }
                else
                {
                    for (int i = 0; i < stack.Quantity; i++)
                    {
                        AppendLootEntry(result, stack.EquipmentId, null);
                    }
                }
            }

            if (team.TeamTreasury > 0)
            {
                AppendLootEntry(result, "Money", (long)team.TeamTreasury * MoneyMultiplier);
            }

            result.Append("}),");
            return result.ToString();
        }

        private static void AppendLootEntry(StringBuilder result, string resource, long? amount)
        {
            result.Append("\tPlaceObj('LootEntryResource', {\n");
            if (amount is not null)
            {
                result.Append($"\t\tMinAmount = {amount},\n");
            }
            result.Append($"\t\tResource = {LuaString(resource)},\n");
            result.Append("\t}),\n");
        }

        private static string CreateCharacterId(string name, HashSet<string> usedIds)
        {
            string cleaned = Regex.Replace(name, "[^A-Za-z0-9_]", "");
            string baseId = "SAD_CC_" + (cleaned.Length > 0 ? cleaned : "Character");
            string id = baseId;
            for (int n = 2; !usedIds.Add(id); n++)
            {
                id = $"{baseId}_{n}";
            }
            return id;
        }

        private static string TraitId(Trait trait) => trait.Name.Replace(" ", "");

        private static long NewTextId() => Random.Shared.NextInt64(100_000_000_000, 1_000_000_000_000);

        private static string LuaString(string value)
        {
            StringBuilder result = new("\"");
            foreach (char c in value)
            {
                result.Append(c switch
                {
                    '\\' => "\\\\",
                    '"' => "\\\"",
                    '\n' => "\\n",
                    '\r' => "",
                    '\t' => "\\t",
                    _ => c.ToString()
                });
            }
            return result.Append('"').ToString();
        }
    }
}
