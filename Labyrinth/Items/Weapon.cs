using System.Globalization;

namespace Labyrinth.Items
{
    /// <summary>
    /// An offensive item with damage, weight, and a finite durability.
    /// </summary>
    public sealed class Weapon : ICollectable
    {
        /// <summary>
        /// Creates a weapon.
        /// </summary>
        /// <param name="name">The weapon's name.</param>
        /// <param name="damage">The damage inflicted; must be positive.</param>
        /// <param name="durability">The remaining uses; must not be negative.</param>
        /// <param name="weight">The weapon's weight in kilograms; must be positive and finite.</param>
        /// <exception cref="ArgumentException">A name or weapon statistic is invalid.</exception>
        public Weapon(string name, int damage, int durability, double weight)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("The weapon name cannot be empty.", nameof(name));
            }
            if (damage <= 0)
            {
                throw new ArgumentException("Weapon damage must be positive.", nameof(damage));
            }
            if (durability < 0)
            {
                throw new ArgumentException("Weapon durability cannot be negative.", nameof(durability));
            }
            if (!double.IsFinite(weight) || weight <= 0)
            {
                throw new ArgumentException("Weapon weight must be positive and finite.", nameof(weight));
            }

            Name = name;
            Damage = damage;
            Durability = durability;
            Weight = weight;
        }

        /// <summary>
        /// Gets the weapon's name.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Gets the damage inflicted by the weapon.
        /// </summary>
        public int Damage { get; }

        /// <summary>
        /// Gets the weapon's remaining durability.
        /// </summary>
        public int Durability { get; private set; }

        /// <summary>
        /// Gets the weapon's weight in kilograms.
        /// </summary>
        public double Weight { get; }

        /// <summary>
        /// Gets whether the weapon has no durability remaining.
        /// </summary>
        public bool IsBroken => Durability == 0;

        /// <summary>
        /// Uses the weapon once, reducing its durability by one.
        /// </summary>
        /// <exception cref="InvalidOperationException">The weapon is broken.</exception>
        public void Use()
        {
            if (IsBroken)
            {
                throw new InvalidOperationException("The weapon is broken.");
            }

            Durability--;
        }

        /// <inheritdoc />
        public override string ToString() =>
            $"Weapon {Name} (Damage: {Damage}, Durability: {Durability}, Weight: {Weight.ToString("0.##", CultureInfo.InvariantCulture)} kg)";
    }
}
