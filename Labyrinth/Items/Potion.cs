namespace Labyrinth.Items
{
    /// <summary>
    /// Effect type of a potion.
    /// </summary>
    public enum PotionKind
    {
        /// <summary>
        /// Restores health.
        /// </summary>
        Healing,

        /// <summary>
        /// Increases strength.
        /// </summary>
        Strength,

        /// <summary>
        /// Increases speed.
        /// </summary>
        Speed,

        /// <summary>
        /// Harms whoever drinks it.
        /// </summary>
        Poison
    }

    /// <summary>
    /// A consumable item with a defined effect and a limited number of doses.
    /// </summary>
    public sealed class Potion : ICollectable
    {
        private int _doses;

        /// <summary>
        /// Creates a potion.
        /// </summary>
        /// <param name="kind">The potion's effect.</param>
        /// <param name="power">The potion's power, from 1 to 10.</param>
        /// <param name="doses">The number of doses; must be at least one.</param>
        /// <exception cref="ArgumentException">The kind is undefined or the power or doses are outside their valid range.</exception>
        public Potion(PotionKind kind, int power, int doses)
        {
            if (!Enum.IsDefined(kind))
            {
                throw new ArgumentException("The potion kind is undefined.", nameof(kind));
            }
            if (power is < 1 or > 10)
            {
                throw new ArgumentException("Potion power must be between 1 and 10.", nameof(power));
            }
            if (doses < 1)
            {
                throw new ArgumentException("A potion must have at least one dose when created.", nameof(doses));
            }

            Kind = kind;
            Power = power;
            _doses = doses;
        }

        /// <summary>
        /// Gets the potion's effect type.
        /// </summary>
        public PotionKind Kind { get; }

        /// <summary>
        /// Gets the potion's power, from 1 to 10.
        /// </summary>
        public int Power { get; }

        /// <summary>
        /// Gets or sets the number of remaining doses. Zero means the potion is empty.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">The assigned dose count is negative.</exception>
        public int Doses
        {
            get => _doses;
            set
            {
                ArgumentOutOfRangeException.ThrowIfNegative(value);
                _doses = value;
            }
        }

        /// <summary>
        /// Gets whether this potion is harmful.
        /// </summary>
        public bool IsHarmful => Kind == PotionKind.Poison;

        /// <summary>
        /// Consumes one dose of the potion.
        /// </summary>
        /// <exception cref="InvalidOperationException">No doses remain.</exception>
        public void Drink()
        {
            if (Doses == 0)
            {
                throw new InvalidOperationException("The potion has no doses remaining.");
            }

            Doses--;
        }

        /// <inheritdoc />
        public override string ToString() => $"Potion {Kind} (Power: {Power}, Doses: {Doses})";
    }
}
