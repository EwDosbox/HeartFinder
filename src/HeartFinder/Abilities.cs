
namespace HeartFinder
{
    public class Abilities
    {
        #region Private
        private readonly AbilityScore _str;
        private readonly AbilityScore _dex;
        private readonly AbilityScore _con;
        private readonly AbilityScore _ine;
        private readonly AbilityScore _wis;
        private readonly AbilityScore _cha;
        #endregion
        #region Properties
        public AbilityScore Strength { get; }
        public AbilityScore Dexterity { get; }
        public AbilityScore Constitution { get; }
        public AbilityScore Intelligence { get; }
        public AbilityScore Wisdom { get; }
        public AbilityScore Charisma { get; }
        #endregion
        #region  Constructors
        public Abilities(MInt str, MInt dex, MInt con, MInt ine, MInt wis, MInt cha)
        {
            _str = new AbilityScore(Ability.Strength, str);
            _dex = new AbilityScore(Ability.Dexterity, dex);
            _con = new AbilityScore(Ability.Constitution, con);
            _ine = new AbilityScore(Ability.Intelligence, ine);
            _wis = new AbilityScore(Ability.Wisdom, wis);
            _cha = new AbilityScore(Ability.Charisma, cha);
        }
        #endregion
        #region Methods
        #endregion
    }
}