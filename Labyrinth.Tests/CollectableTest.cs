using Labyrinth.Items;

namespace LabyrinthTest;

[TestFixture]
public class CollectableTest
{
    [Test]
    public void TreasureConstructorStoresItsValues()
    {
        var treasure = new Treasure("Rubis", 250, TreasureRarity.Rare);

        using var all = Assert.EnterMultipleScope();
        Assert.That(treasure.Name, Is.EqualTo("Rubis"));
        Assert.That(treasure.Value, Is.EqualTo(250));
        Assert.That(treasure.Rarity, Is.EqualTo(TreasureRarity.Rare));
        Assert.That(treasure.ToString(), Is.EqualTo("Treasure Rubis (Rare, 250 or)"));
    }

    [TestCase("")]
    [TestCase("   ")]
    public void TreasureConstructorRejectsEmptyName(string name) =>
        Assert.Throws<ArgumentException>(() => new Treasure(name, 1, TreasureRarity.Common));

    [TestCase(0)]
    [TestCase(-1)]
    public void TreasureConstructorRejectsNonPositiveValue(int value) =>
        Assert.Throws<ArgumentException>(() => new Treasure("Gem", value, TreasureRarity.Common));

    [Test]
    public void TreasureConstructorRejectsUndefinedRarity() =>
        Assert.Throws<ArgumentException>(() => new Treasure("Gem", 1, (TreasureRarity)99));

    [Test]
    public void PotionConstructorStoresItsValuesAndIdentifiesPoison()
    {
        var potion = new Potion(PotionKind.Poison, 10, 2);

        using var all = Assert.EnterMultipleScope();
        Assert.That(potion.Kind, Is.EqualTo(PotionKind.Poison));
        Assert.That(potion.Power, Is.EqualTo(10));
        Assert.That(potion.Doses, Is.EqualTo(2));
        Assert.That(potion.IsHarmful, Is.True);
        Assert.That(potion.ToString(), Is.EqualTo("Potion Poison (Power: 10, Doses: 2)"));
    }

    [Test]
    public void NonPoisonPotionIsNotHarmful() =>
        Assert.That(new Potion(PotionKind.Healing, 1, 1).IsHarmful, Is.False);

    [TestCase(0)]
    [TestCase(11)]
    public void PotionConstructorRejectsPowerOutsideRange(int power) =>
        Assert.Throws<ArgumentException>(() => new Potion(PotionKind.Healing, power, 1));

    [TestCase(0)]
    [TestCase(-1)]
    public void PotionConstructorRejectsNoDoses(int doses) =>
        Assert.Throws<ArgumentException>(() => new Potion(PotionKind.Healing, 1, doses));

    [Test]
    public void PotionConstructorRejectsUndefinedKind() =>
        Assert.Throws<ArgumentException>(() => new Potion((PotionKind)99, 1, 1));

    [Test]
    public void DrinkConsumesDoseAndThrowsWhenEmpty()
    {
        var potion = new Potion(PotionKind.Speed, 3, 1);

        potion.Drink();

        using var all = Assert.EnterMultipleScope();
        Assert.That(potion.Doses, Is.Zero);
        Assert.Throws<InvalidOperationException>(potion.Drink);
    }

    [Test]
    public void PotionDoesNotAllowNegativeDosesToBeAssigned() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new Potion(PotionKind.Healing, 1, 1).Doses = -1);

    [Test]
    public void WeaponConstructorStoresItsValues()
    {
        var weapon = new Weapon("Épée", 12, 3, 2.5);

        using var all = Assert.EnterMultipleScope();
        Assert.That(weapon.Name, Is.EqualTo("Épée"));
        Assert.That(weapon.Damage, Is.EqualTo(12));
        Assert.That(weapon.Durability, Is.EqualTo(3));
        Assert.That(weapon.Weight, Is.EqualTo(2.5));
        Assert.That(weapon.IsBroken, Is.False);
        Assert.That(weapon.ToString(), Is.EqualTo("Weapon Épée (Damage: 12, Durability: 3, Weight: 2.5 kg)"));
    }

    [Test]
    public void WeaponCanBeCreatedBroken()
    {
        var weapon = new Weapon("Épée", 12, 0, 2.5);

        Assert.That(weapon.IsBroken, Is.True);
    }

    [TestCase("")]
    [TestCase("   ")]
    public void WeaponConstructorRejectsEmptyName(string name) =>
        Assert.Throws<ArgumentException>(() => new Weapon(name, 1, 1, 1));

    [TestCase(0)]
    [TestCase(-1)]
    public void WeaponConstructorRejectsNonPositiveDamage(int damage) =>
        Assert.Throws<ArgumentException>(() => new Weapon("Épée", damage, 1, 1));

    [Test]
    public void WeaponConstructorRejectsNegativeDurability() =>
        Assert.Throws<ArgumentException>(() => new Weapon("Épée", 1, -1, 1));

    [TestCase(0)]
    [TestCase(-1)]
    [TestCase(double.NaN)]
    [TestCase(double.PositiveInfinity)]
    public void WeaponConstructorRejectsInvalidWeight(double weight) =>
        Assert.Throws<ArgumentException>(() => new Weapon("Épée", 1, 1, weight));

    [Test]
    public void UseReducesDurabilityAndThrowsWhenBroken()
    {
        var weapon = new Weapon("Épée", 12, 1, 2.5);

        weapon.Use();

        using var all = Assert.EnterMultipleScope();
        Assert.That(weapon.Durability, Is.Zero);
        Assert.That(weapon.IsBroken, Is.True);
        Assert.Throws<InvalidOperationException>(weapon.Use);
    }
}
