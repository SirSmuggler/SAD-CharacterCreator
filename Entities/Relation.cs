namespace SAD_Character_Creator
{
    // A relation from the owning character to another team member
    internal class CharacterRelation
    {
        public Guid CharacterId { get; set; }
        public string Relationship { get; set; } = "";
        public int Opinion { get; set; }
    }

    // Counterpart is the relation automatically given to the target, null when the relation is one-sided
    internal record RelationType(string Name, string? Counterpart, int DefaultOpinion);

    internal static class RelationTypes
    {
        public const int MinOpinion = -100;
        public const int MaxOpinion = 100;

        public static readonly IReadOnlyList<RelationType> All =
        [
            new("Child", "Parent", 40),
            new("ChildInLaw", "ParentInLaw", 15),
            new("Cousin", "Cousin", 10),
            new("Exlover", "Exlover", 0),
            new("Exspouse", "Exspouse", 0),
            new("Fiance", "Fiance", 45),
            new("Grandchild", "Grandparent", 30),
            new("Grandparent", "Grandchild", 30),
            new("Guardian", "Ward", 25),
            new("Halfsibling", "Halfsibling", 20),
            new("Jilted", null, -10),
            new("LoveInterest", null, 35),
            new("Lover", "Lover", 35),
            new("Nephew", "Uncle", 15),
            new("Parent", "Child", 40),
            new("ParentInLaw", "ChildInLaw", 15),
            new("Sibling", "Sibling", 20),
            new("Spouse", "Spouse", 50),
            new("Stepchild", "Stepparent", 25),
            new("Stepparent", "Stepchild", 25),
            new("Uncle", "Nephew", 15),
            new("Ward", "Guardian", 25),
        ];

        public static RelationType? Find(string name) => All.FirstOrDefault(t => t.Name == name);
    }
}
