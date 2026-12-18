
namespace HeartFinder
{
    public enum BonusType
    {
        Untyped,
        Enhancement,
        Morale,
        Luck,
        Sacred,
        Profane,
        Insight,
        Competence,
        Resistance,
        Deflection,
        Armor,
        Shield,
        NaturalArmor,
        Dodge,
        Size,
        Circumstance,
        Alchemical,
        Penalty
    }

    public sealed record BonusModifier(
        BonusDestination Destination,
        BonusType Type,
        MInt Value,
        string Source,
        Func<Character, bool>? Condition = null
    );
}
