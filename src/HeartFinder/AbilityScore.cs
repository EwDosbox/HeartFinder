namespace HeartFinder
{
    public class AbilityScore
    {
        #region Private
        private readonly Character _character;
        private readonly Ability _ability;
        private readonly MInt _base;
        #endregion
        #region Properties
        public Ability Ability { get; }
        public MInt Base { get; }
        public MInt Score
        {
            get { return _base + BonusCalculator.BonusTo(new AbilityScoreDestination(_ability), _character); }
        }
        public MInt Modifier
        {
            get { return (Score - 10) / 2; }
        }
        #endregion
        #region  Constructors
        public AbilityScore(Character character, Ability ability, MInt baseScore)
        {
            _character = character;
            _ability = ability;
            _base = baseScore;
        }
        #endregion
        #region Methods
        #endregion
    }

}