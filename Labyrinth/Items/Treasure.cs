namespace Labyrinth.Items
{
    /// <summary>
    /// Rarity level of a treasure.
    /// </summary>
    public enum TreasureRarity
    {
        /// <summary>
        /// A commonly found treasure.
        /// </summary>
        Common,

        /// <summary>
        /// An uncommon treasure of significant value.
        /// </summary>
        Rare,

        /// <summary>
        /// An exceptionally rare treasure.
        /// </summary>
        Legendary
    }

    /// <summary>
    /// A valuable object that can be collected in the labyrinth.
    /// </summary>
    public sealed class Treasure : ICollectable
    {
        /// <summary>
        /// Creates a treasure.
        /// </summary>
        /// <param name="name">The treasure's name.</param>
        /// <param name="value">The treasure's value in gold coins; must be positive.</param>
        /// <param name="rarity">The treasure's rarity.</param>
        /// <exception cref="ArgumentException">The name is empty, the value is not positive, or the rarity is undefined.</exception>
        public Treasure(string name, int value, TreasureRarity rarity)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("The treasure name cannot be empty.", nameof(name));
            }
            if (value <= 0)
            {
                throw new ArgumentException("The treasure value must be positive.", nameof(value));
            }
            if (!Enum.IsDefined(rarity))
            {
                throw new ArgumentException("The treasure rarity is undefined.", nameof(rarity));
            }

            Name = name;
            Value = value;
            Rarity = rarity;
        }

        /// <summary>
        /// Gets the treasure's name.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Gets the treasure's value in gold coins.
        /// </summary>
        public int Value { get; }

        /// <summary>
        /// Gets the treasure's rarity.
        /// </summary>
        public TreasureRarity Rarity { get; }

        /// <inheritdoc />
        public override string ToString() => $"Treasure {Name} ({Rarity}, {Value} or)";
    }
}
