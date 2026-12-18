namespace HeartFinder
{
    public abstract record BonusDestination;

    public sealed record AbilityScoreDestination(Ability Ability) : BonusDestination;
    //public sealed record SavingThrowDestination(SaveType Save) : BonusDestination;
    //public sealed record SkillDestination(SkillType Skill) : BonusDestination;
    public sealed record ArmorClassDestination : BonusDestination;
}