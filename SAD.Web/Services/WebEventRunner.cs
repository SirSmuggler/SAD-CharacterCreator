using SAD_Character_Creator;
using SAD.Web.Dialogs;

namespace SAD.Web.Services
{
    // Runs a single event from start to finish: targets, choice, effects and a summary
    public class WebEventRunner(DialogService dialogs, DataStore dataStore, Team team) : IEventInteraction
    {
        public EventEngine Engine { get; } = new(dataStore);

        public async Task Run(GameEvent gameEvent, string caption, bool journey)
        {
            List<Character> targets = await Engine.ResolveTargets(gameEvent, team, this);
            string description = EventEngine.FormatDescription(gameEvent, gameEvent.Target.Type == EventTargetType.Team ? [] : targets);

            EventOption option = await dialogs.Show<EventDialog, EventOption>(new()
            {
                ["Event"] = gameEvent,
                ["Description"] = description,
                ["Caption"] = caption,
                ["Team"] = team
            }) ?? gameEvent.Options[0];

            List<string> log = await Engine.ApplyOption(gameEvent, option, team, targets, this);
            EventEngine.Record(gameEvent, team, journey);
            if (log.Count > 0)
            {
                await dialogs.Message(gameEvent.Name, string.Join(Environment.NewLine, log));
            }
        }

        public async ValueTask<Character> SelectMember(GameEvent gameEvent, IReadOnlyList<Character> candidates)
        {
            if (candidates.Count == 1)
                return candidates[0];
            return await dialogs.Select(gameEvent.Name, "Select a team member.", candidates, c => c.FullName) ?? candidates[0];
        }

        public async ValueTask<int> SelectAttribute(GameEvent gameEvent, Character member, EventEffect effect)
        {
            List<SAD_Character_Creator.Attribute> attributes = dataStore.Attributes.Values.OrderBy(a => a.Name).ToList();
            string prompt = effect.Type == EventEffectType.SetInclination
                ? $"Select the attribute {member.FullName} becomes {effect.Inclination?.ToString().ToLowerInvariant() ?? "neutral"} towards."
                : $"Select the attribute that changes by {effect.Value:+0;-0;0} for {member.FullName}.";
            SAD_Character_Creator.Attribute? selected = await dialogs.Select(gameEvent.Name, prompt, attributes,
                a => $"{a.Name} ({member.GetAttribute(a.Id)}{FormatInclination(member, a.Id)})");
            return (selected ?? attributes[0]).Id;
        }

        public async ValueTask<Food?> SelectFood(GameEvent gameEvent, Character member, IReadOnlyList<Food> foods)
        {
            return await dialogs.Select(gameEvent.Name, $"Select a new favorite food for {member.FullName}.", foods, f => f.Name) ?? foods[0];
        }

        public async ValueTask<RelaxationActivity?> SelectRelaxation(GameEvent gameEvent, Character member, IReadOnlyList<RelaxationActivity> activities)
        {
            return await dialogs.Select(gameEvent.Name, $"Select a new favorite relaxation for {member.FullName}.", activities, r => r.Name) ?? activities[0];
        }

        public async ValueTask OpenBlackMarket(GameEvent gameEvent, IReadOnlyList<Equipment> items, int markupPercent)
        {
            await dialogs.Show<EquipmentShopDialog, bool>(new()
            {
                ["Team"] = team,
                ["Stock"] = items.ToList(),
                ["Title"] = gameEvent.Name,
                ["Hint"] = $"Prices are {markupPercent}% above normal. The dealer does not buy anything.",
                ["BlackMarket"] = true,
                ["MarkupPercent"] = markupPercent
            });
        }

        private static string FormatInclination(Character member, int attributeId)
        {
            Inclination? inclination = member.AttributeValues.FirstOrDefault(v => v.AttributeId == attributeId)?.Inclination;
            return inclination is null ? "" : $", {inclination}";
        }
    }
}
