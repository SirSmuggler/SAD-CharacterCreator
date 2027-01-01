namespace SAD_Character_Creator
{
    // UI callbacks needed while an event's effects are applied. Asynchronous so a browser UI can wait for the user
    public interface IEventInteraction
    {
        ValueTask<Character> SelectMember(GameEvent gameEvent, IReadOnlyList<Character> candidates);
        ValueTask<int> SelectAttribute(GameEvent gameEvent, Character member, EventEffect effect);
        ValueTask<Food?> SelectFood(GameEvent gameEvent, Character member, IReadOnlyList<Food> foods);
        ValueTask<RelaxationActivity?> SelectRelaxation(GameEvent gameEvent, Character member, IReadOnlyList<RelaxationActivity> activities);
        ValueTask OpenBlackMarket(GameEvent gameEvent, IReadOnlyList<Equipment> items, int markupPercent);
    }

    // Selects events for a team and applies their effects
    public class EventEngine
    {
        public const string CharacterPlaceholder = "<Character>";

        private readonly DataStore dataStore;
        private readonly Random random;

        public EventEngine(DataStore dataStore, Random? random = null)
        {
            this.dataStore = dataStore;
            this.random = random ?? Random.Shared;
        }

        // Members that meet every member condition. Null when the event's conditions are not met
        public List<Character>? GetQualifyingMembers(GameEvent gameEvent, Team team)
        {
            foreach (EventCondition condition in gameEvent.Conditions.Where(c => c.Type == EventConditionType.TreasuryAtLeast))
            {
                if (team.TeamTreasury < condition.Value)
                    return null;
            }

            List<EventCondition> memberConditions = gameEvent.Conditions.Where(c => c.Type != EventConditionType.TreasuryAtLeast).ToList();
            List<Character> members = team.Characters.Where(m => memberConditions.All(c => IsMet(c, m))).ToList();
            return members.Count > 0 ? members : null;
        }

        private static bool IsMet(EventCondition condition, Character member) => condition.Type switch
        {
            EventConditionType.AttributeAtLeast => condition.AttributeId is int id && member.GetAttribute(id) >= condition.Value,
            EventConditionType.AttributeAtMost => condition.AttributeId is int id && member.GetAttribute(id) <= condition.Value,
            EventConditionType.HasTrait => member.Traits.Any(t => t.Id == condition.TraitId),
            EventConditionType.HasNegativeTrait => member.Traits.Any(t => t.IsNegative),
            _ => true
        };

        public bool IsAvailable(GameEvent gameEvent, Team team, bool journey)
        {
            if (journey ? !gameEvent.Journey : !gameEvent.EndOfYear)
                return false;
            if (gameEvent.ScenarioIds.Count > 0 && !gameEvent.ScenarioIds.Contains(team.ScenarioId ?? DataStore.DefaultScenarioId))
                return false;
            if (gameEvent.DifficultyIds.Count > 0 && !gameEvent.DifficultyIds.Contains(team.DifficultyId ?? DataStore.DefaultDifficultyId))
                return false;
            if (!gameEvent.Repeatable && team.EventHistory.Any(r => r.EventId == gameEvent.Id))
                return false;
            List<Character>? members = GetQualifyingMembers(gameEvent, team);
            return members is not null && GetTargetCandidates(gameEvent, members).Count > 0;
        }

        private Dictionary<EventClassification, List<GameEvent>> GetPools(Team team, bool journey)
        {
            return Enum.GetValues<EventClassification>().ToDictionary(
                c => c,
                c => dataStore.Events.Values.Where(e => e.Classification == c && IsAvailable(e, team, journey)).ToList());
        }

        // One random event for the year that was just played, null if no event is available
        public GameEvent? SelectEndOfYearEvent(Team team)
        {
            Dictionary<EventClassification, List<GameEvent>> pools = GetPools(team, journey: false);

            bool lastYear = team.CurrentYear >= team.PreparationYears;
            bool hadPositive = team.EventHistory.Any(r => !r.Journey && r.Classification == EventClassification.Positive);
            List<GameEvent> pool;
            if (lastYear && !hadPositive && pools[EventClassification.Positive].Count > 0)
            {
                // Protects the team from extreme bad luck
                pool = pools[EventClassification.Positive];
            }
            else
            {
                EventClassification[] classes = Enum.GetValues<EventClassification>();
                pool = pools[classes[random.Next(classes.Length)]];
                if (pool.Count == 0)
                {
                    pool = pools.Values.SelectMany(p => p).ToList();
                }
            }

            return pool.Count == 0 ? null : pool[random.Next(pool.Count)];
        }

        // Shuffled classification slots for the journey, events are picked per slot by SelectJourneyEvent
        public List<EventClassification> PlanJourney(Team team)
        {
            (Scenario scenario, Difficulty difficulty) = dataStore.ResolveScenario(team);
            Dictionary<EventClassification, int> counts = new()
            {
                [EventClassification.Positive] = Difficulty.ApplyModifier(scenario.JourneyPositiveEvents, difficulty.JourneyPositiveModifier),
                [EventClassification.Neutral] = Difficulty.ApplyModifier(scenario.JourneyNeutralEvents, difficulty.JourneyNeutralModifier),
                [EventClassification.Negative] = Difficulty.ApplyModifier(scenario.JourneyNegativeEvents, difficulty.JourneyNegativeModifier)
            };

            List<EventClassification> slots = [];
            foreach ((EventClassification classification, int count) in counts)
            {
                slots.AddRange(Enumerable.Repeat(classification, count));
            }
            return slots.OrderBy(_ => random.Next()).ToList();
        }

        // One random event of the classification that is available now, null if none
        public GameEvent? SelectJourneyEvent(Team team, EventClassification classification)
        {
            List<GameEvent> pool = dataStore.Events.Values
                .Where(e => e.Classification == classification && IsAvailable(e, team, journey: true))
                .ToList();
            return pool.Count == 0 ? null : pool[random.Next(pool.Count)];
        }

        // Members matching the target definition, before random selection or tie breaking
        private static List<Character> GetTargetCandidates(GameEvent gameEvent, List<Character> members)
        {
            EventTarget target = gameEvent.Target;
            return target.Type switch
            {
                EventTargetType.HasTrait => members.Where(m => m.Traits.Any(t => t.Id == target.TraitId)).ToList(),
                EventTargetType.HasNegativeTrait => members.Where(m => m.Traits.Any(t => t.IsNegative)).ToList(),
                EventTargetType.HighestAttribute or EventTargetType.LowestAttribute when target.AttributeId is null => [],
                _ => members
            };
        }

        // Resolves the members affected by the event, the user is asked when the target is UserChoice
        public async ValueTask<List<Character>> ResolveTargets(GameEvent gameEvent, Team team, IEventInteraction interaction)
        {
            List<Character> members = GetQualifyingMembers(gameEvent, team) ?? [];
            List<Character> candidates = GetTargetCandidates(gameEvent, members);
            EventTarget target = gameEvent.Target;
            int count = Math.Max(1, target.Count);

            switch (target.Type)
            {
                case EventTargetType.Team:
                    return team.Characters.ToList();
                case EventTargetType.RandomMembers:
                case EventTargetType.HasTrait:
                case EventTargetType.HasNegativeTrait:
                    return Shuffle(candidates).Take(count).ToList();
                case EventTargetType.HighestAttribute:
                    return Shuffle(candidates).OrderByDescending(m => m.GetAttribute(target.AttributeId!.Value)).Take(count).ToList();
                case EventTargetType.LowestAttribute:
                    return Shuffle(candidates).OrderBy(m => m.GetAttribute(target.AttributeId!.Value)).Take(count).ToList();
                case EventTargetType.Oldest:
                    return Shuffle(candidates).OrderByDescending(m => m.Age).Take(count).ToList();
                case EventTargetType.Youngest:
                    return Shuffle(candidates).OrderBy(m => m.Age).Take(count).ToList();
                case EventTargetType.UserChoice:
                    List<Character> chosen = [];
                    for (int i = 0; i < count && chosen.Count < candidates.Count; i++)
                    {
                        chosen.Add(await interaction.SelectMember(gameEvent, candidates.Except(chosen).ToList()));
                    }
                    return chosen;
                default:
                    return candidates;
            }
        }

        // Shuffling first makes the stable sorts above break ties at random
        private List<Character> Shuffle(List<Character> members) => members.OrderBy(_ => random.Next()).ToList();

        public static string FormatDescription(GameEvent gameEvent, IReadOnlyList<Character> targets)
        {
            string names = targets.Count switch
            {
                0 => "The team",
                1 => targets[0].FullName,
                _ => string.Join(", ", targets.Take(targets.Count - 1).Select(t => t.FullName)) + " and " + targets[^1].FullName
            };
            return gameEvent.Description.Replace(CharacterPlaceholder, names);
        }

        public static bool CanAfford(EventOption option, Team team) => option.Cost <= team.TeamTreasury;

        public static void Record(GameEvent gameEvent, Team team, bool journey)
        {
            team.EventHistory.Add(new EventRecord
            {
                EventId = gameEvent.Id,
                Classification = gameEvent.Classification,
                Journey = journey,
                Year = team.CurrentYear
            });
        }

        // Applies the chosen option and returns a description of what happened
        public async ValueTask<List<string>> ApplyOption(GameEvent gameEvent, EventOption option, Team team, List<Character> targets, IEventInteraction interaction)
        {
            List<string> log = [];
            if (option.Cost > 0)
            {
                int paid = Math.Min(option.Cost, team.TeamTreasury);
                team.TeamTreasury -= paid;
                log.Add($"The team paid {paid:N0} credits.");
            }

            List<Character> current = targets;
            foreach (EventEffect effect in option.Effects)
            {
                switch (effect.Type)
                {
                    case EventEffectType.Credits:
                        int change = Math.Max(effect.Value, -team.TeamTreasury);
                        team.TeamTreasury += change;
                        log.Add(change >= 0 ? $"The team gained {change:N0} credits." : $"The team lost {-change:N0} credits.");
                        break;

                    case EventEffectType.Attribute:
                        foreach (Character member in current)
                        {
                            int attributeId = await ResolveAttribute(gameEvent, member, effect, interaction);
                            int before = member.GetAttribute(attributeId);
                            int delta = Math.Max(effect.Value, -before);
                            member.ApplyAttribute(attributeId, delta, null);
                            log.Add($"{member.FullName}: {AttributeName(attributeId)} {delta:+0;-0;0}.");
                        }
                        break;

                    case EventEffectType.SetInclination:
                        foreach (Character member in current)
                        {
                            int attributeId = await ResolveAttribute(gameEvent, member, effect, interaction);
                            member.ApplyAttribute(attributeId, 0, effect.Inclination);
                            Inclination? result = member.AttributeValues.First(a => a.AttributeId == attributeId).Inclination;
                            log.Add($"{member.FullName}: {AttributeName(attributeId)} is now {result?.ToString() ?? "neutral"}.");
                        }
                        break;

                    case EventEffectType.AddTrait:
                        if (effect.TraitId is int addId && dataStore.Traits.TryGetValue(addId, out Trait? addTrait))
                        {
                            foreach (Character member in current.Where(m => !m.Traits.Any(t => t.Id == addId)))
                            {
                                member.Traits.Add(addTrait);
                                log.Add($"{member.FullName} gained the trait {addTrait.Name}.");
                            }
                        }
                        break;

                    case EventEffectType.RemoveTrait:
                        foreach (Character member in current)
                        {
                            Trait? trait = member.Traits.FirstOrDefault(t => t.Id == effect.TraitId);
                            if (trait is not null)
                            {
                                member.Traits.Remove(trait);
                                log.Add($"{member.FullName} lost the trait {trait.Name}.");
                            }
                        }
                        break;

                    case EventEffectType.RemoveRandomNegativeTrait:
                        foreach (Character member in current)
                        {
                            List<Trait> negative = member.Traits.Where(t => t.IsNegative).ToList();
                            if (negative.Count > 0)
                            {
                                Trait trait = negative[random.Next(negative.Count)];
                                member.Traits.Remove(trait);
                                log.Add($"{member.FullName} lost the trait {trait.Name}.");
                            }
                        }
                        break;

                    case EventEffectType.GainEquipment:
                    case EventEffectType.LoseEquipment:
                        if (string.IsNullOrEmpty(effect.EquipmentId))
                            break;
                        EquipmentStack? stack = team.Equipment.FirstOrDefault(s => s.EquipmentId == effect.EquipmentId);
                        string itemName = dataStore.Equipment.TryGetValue(effect.EquipmentId, out Equipment? item) ? item.Name : effect.EquipmentId;
                        if (effect.Type == EventEffectType.GainEquipment)
                        {
                            if (stack is null)
                            {
                                stack = new EquipmentStack { EquipmentId = effect.EquipmentId };
                                team.Equipment.Add(stack);
                            }
                            stack.Quantity += effect.Value;
                            log.Add($"The team gained {effect.Value} x {itemName}.");
                        }
                        else if (stack is not null)
                        {
                            int lost = Math.Min(effect.Value, stack.Quantity);
                            stack.Quantity -= lost;
                            if (stack.Quantity == 0)
                            {
                                team.Equipment.Remove(stack);
                            }
                            log.Add($"The team lost {lost} x {itemName}.");
                        }
                        break;

                    case EventEffectType.BlackMarket:
                        List<Equipment> items = dataStore.Equipment.Values
                            .GroupBy(e => e.Category)
                            .SelectMany(g => g.OrderBy(_ => random.Next()).Take(effect.ItemsPerCategory))
                            .ToList();
                        await interaction.OpenBlackMarket(gameEvent, items, effect.MarkupPercent);
                        break;

                    case EventEffectType.AddFavoriteFood:
                        if (string.IsNullOrEmpty(effect.FoodId))
                            break;
                        foreach (Character member in current)
                        {
                            List<Food> available = dataStore.Foods.Values
                                .Where(f => !member.FavoriteFoodIds.Contains(f.Id))
                                .OrderBy(f => f.Name)
                                .ToList();
                            Food? food = effect.FoodId switch
                            {
                                EventEffect.RandomFood => available.Count > 0 ? available[random.Next(available.Count)] : null,
                                EventEffect.UserSelectsFood => available.Count > 0 ? await interaction.SelectFood(gameEvent, member, available) : null,
                                _ => available.FirstOrDefault(f => f.Id == effect.FoodId)
                            };
                            if (food is not null)
                            {
                                member.FavoriteFoodIds.Add(food.Id);
                                log.Add($"{member.FullName} now has {food.Name} as a favorite food.");
                            }
                        }
                        break;

                    case EventEffectType.AddFavoriteRelaxation:
                        if (string.IsNullOrEmpty(effect.RelaxationId))
                            break;
                        foreach (Character member in current)
                        {
                            List<RelaxationActivity> available = dataStore.RelaxationActivities.Values
                                .Where(r => !member.FavoriteRelaxationIds.Contains(r.Id))
                                .OrderBy(r => r.Name)
                                .ToList();
                            RelaxationActivity? relaxation = effect.RelaxationId switch
                            {
                                EventEffect.RandomRelaxation => available.Count > 0 ? available[random.Next(available.Count)] : null,
                                EventEffect.UserSelectsRelaxation => available.Count > 0 ? await interaction.SelectRelaxation(gameEvent, member, available) : null,
                                _ => available.FirstOrDefault(r => r.Id == effect.RelaxationId)
                            };
                            if (relaxation is not null)
                            {
                                member.FavoriteRelaxationIds.Add(relaxation.Id);
                                log.Add($"{member.FullName} now has {relaxation.Name} as a favorite relaxation.");
                            }
                        }
                        break;

                    case EventEffectType.SelectMember:
                        if (current.Count > 1)
                        {
                            current = [await interaction.SelectMember(gameEvent, current)];
                        }
                        break;
                }
            }
            return log;
        }

        private async ValueTask<int> ResolveAttribute(GameEvent gameEvent, Character member, EventEffect effect, IEventInteraction interaction)
        {
            if (effect.AttributeId == EventEffect.RandomAttribute)
            {
                int[] ids = dataStore.Attributes.Keys.ToArray();
                return ids[random.Next(ids.Length)];
            }
            return effect.AttributeId ?? await interaction.SelectAttribute(gameEvent, member, effect);
        }

        private string AttributeName(int attributeId) =>
            dataStore.Attributes.TryGetValue(attributeId, out Attribute? attribute) ? attribute.Name : attributeId.ToString();
    }
}
