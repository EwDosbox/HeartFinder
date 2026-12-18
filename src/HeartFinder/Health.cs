
namespace HeartFinder
{
    public class Health
    {
        #region Private
        private Character _character;
        private MInt[] diceRolls;
        #endregion
        #region Properties
        public IReadOnlyCollection<MInt> DiceRolls { get; }
        public MInt HD { get { return diceRolls.Length; } }
        #endregion
        #region  Constructors
        public Health(Character character)
        {
            _character = character;
        }
        #endregion
        #region Methods
        #endregion
    }
}