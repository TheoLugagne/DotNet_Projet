using Labyrinth.Items;

namespace LabyrinthTest;

[TestFixture]
public class InventoryQueries
{
    private MyInventory _inventory = null!;

    [SetUp]
    public void SetUp()
    {
        _inventory = new MyInventory();
        foreach (var item in SampleItems())
        {
            _inventory.MoveItemFrom(new MyInventory(item));
        }
    }

    [Test]
    public void WhereAndOfTypeReturnAllTreasures()
    {
        var treasures = _inventory.Items.OfType<Treasure>().ToArray();

        Assert.That(treasures, Has.Length.EqualTo(6));
    }

    [Test]
    public void WhereReturnsTreasuresWorthMoreThanOneHundred()
    {
        var treasures = _inventory.Items.OfType<Treasure>().Where(treasure => treasure.Value > 100)
            .Select(treasure => treasure.Value);

        Assert.That(treasures, Is.EquivalentTo(new[] { 250, 500, 400, 120 }));
    }

    [Test]
    public void WhereReturnsUnbrokenWeaponsLighterThanFiveKilograms()
    {
        var weapons = _inventory.Items.OfType<Weapon>()
            .Where(weapon => !weapon.IsBroken && weapon.Weight < 5)
            .Select(weapon => weapon.Name);

        Assert.That(weapons, Is.EquivalentTo(new[] { "Épée", "Dague" }));
    }

    [Test]
    public void WhereReturnsBeneficialPotionsWithAtLeastTwoDoses()
    {
        var potions = _inventory.Items.OfType<Potion>()
            .Where(potion => !potion.IsHarmful && potion.Doses >= 2)
            .Select(potion => potion.Kind);

        Assert.That(potions, Is.EquivalentTo(new[] { PotionKind.Healing, PotionKind.Speed }));
    }

    [Test]
    public void SelectReturnsNamesOfAllTreasures()
    {
        var names = _inventory.Items.OfType<Treasure>().Select(treasure => treasure.Name);

        Assert.That(names, Is.EqualTo(new[] { "Rubis", "Couronne", "Pièce d'or", "Rubis", "Améthyste", "Saphir" }));
    }

    [Test]
    public void SelectProjectsLegendaryTreasuresToNameAndValue()
    {
        var treasures = _inventory.Items.OfType<Treasure>()
            .Where(treasure => treasure.Rarity == TreasureRarity.Legendary)
            .Select(treasure => new { treasure.Name, treasure.Value });

        Assert.That(treasures, Is.EqualTo(new[]
        {
            new { Name = "Couronne", Value = 500 },
            new { Name = "Rubis", Value = 400 }
        }));
    }

    [Test]
    public void SelectManyFlattensItemsFromSeveralInventories()
    {
        var secondInventory = new MyInventory();
        secondInventory.MoveItemFrom(new MyInventory(new Treasure("Émeraude", 80, TreasureRarity.Rare)));
        secondInventory.MoveItemFrom(new MyInventory(new Potion(PotionKind.Healing, 2, 1)));
        var inventories = new Inventory[] { _inventory, secondInventory };

        var items = inventories.SelectMany(inventory => inventory.Items).ToArray();

        Assert.That(items, Has.Length.EqualTo(17));
        Assert.That(items.Count(item => item is Treasure), Is.EqualTo(7));
        Assert.That(items.Count(item => item is Potion), Is.EqualTo(5));
    }

    [Test]
    public void SelectReturnsDistinctItemTypesAsStrings()
    {
        var types = _inventory.Items.Select(item => item.GetType().Name).Distinct().OrderBy(name => name);

        Assert.That(types, Is.EqualTo(new[] { "Key", "Potion", "Treasure", "Weapon" }));
    }

    [Test]
    public void OrderByReturnsTreasuresByDescendingValue()
    {
        var values = _inventory.Items.OfType<Treasure>()
            .OrderByDescending(treasure => treasure.Value)
            .Select(treasure => treasure.Value);

        Assert.That(values, Is.EqualTo(new[] { 500, 400, 250, 120, 75, 1 }));
    }

    [Test]
    public void OrderByAndThenBySortTreasuresByRarityThenName()
    {
        var treasures = _inventory.Items.OfType<Treasure>()
            .OrderBy(treasure => treasure.Rarity)
            .ThenBy(treasure => treasure.Name)
            .Select(treasure => (treasure.Rarity, treasure.Name));

        Assert.That(treasures, Is.EqualTo(new[]
        {
            (TreasureRarity.Common, "Pièce d'or"),
            (TreasureRarity.Common, "Saphir"),
            (TreasureRarity.Rare, "Améthyste"),
            (TreasureRarity.Rare, "Rubis"),
            (TreasureRarity.Legendary, "Couronne"),
            (TreasureRarity.Legendary, "Rubis")
        }));
    }

    [Test]
    public void OrderByAndThenBySortWeaponsByDamageThenDurability()
    {
        var weapons = _inventory.Items.OfType<Weapon>()
            .OrderByDescending(weapon => weapon.Damage)
            .ThenBy(weapon => weapon.Durability)
            .Select(weapon => weapon.Name);

        Assert.That(weapons, Is.EqualTo(new[] { "Marteau", "Épée", "Dague" }));
    }

    [Test]
    public void TakeReturnsThreeMostValuableTreasures()
    {
        var treasures = _inventory.Items.OfType<Treasure>()
            .OrderByDescending(treasure => treasure.Value)
            .Take(3)
            .Select(treasure => treasure.Value);

        Assert.That(treasures, Is.EqualTo(new[] { 500, 400, 250 }));
    }

    [Test]
    public void SkipAndFirstReturnTheSecondLightestWeapon()
    {
        var weapon = _inventory.Items.OfType<Weapon>()
            .OrderBy(weapon => weapon.Weight)
            .Skip(1)
            .First();

        Assert.That(weapon.Name, Is.EqualTo("Épée"));
    }

    [Test]
    public void CountReturnsTheNumberOfItemsInEachCategory()
    {
        var items = _inventory.Items;

        using var all = Assert.EnterMultipleScope();
        Assert.That(items.OfType<Treasure>().Count(), Is.EqualTo(6));
        Assert.That(items.OfType<Potion>().Count(), Is.EqualTo(4));
        Assert.That(items.OfType<Weapon>().Count(), Is.EqualTo(3));
    }

    [Test]
    public void SumReturnsTheTotalTreasureValue()
    {
        var total = _inventory.Items.OfType<Treasure>().Sum(treasure => treasure.Value);

        Assert.That(total, Is.EqualTo(1346));
    }

    [Test]
    public void AverageReturnsCommonTreasureValueAndHandlesNoCommonTreasures()
    {
        var commonAverage = _inventory.Items.OfType<Treasure>()
            .Where(treasure => treasure.Rarity == TreasureRarity.Common)
            .Select(treasure => (double?)treasure.Value)
            .Average() ?? 0;
        var noCommonAverage = Enumerable.Empty<Treasure>()
            .Select(treasure => (double?)treasure.Value)
            .Average() ?? 0;

        using var all = Assert.EnterMultipleScope();
        Assert.That(commonAverage, Is.EqualTo(60.5));
        Assert.That(noCommonAverage, Is.Zero);
    }

    [Test]
    public void MinMaxFindHeaviestWeaponAndWeaponWithMostDurability()
    {
        var weapons = _inventory.Items.OfType<Weapon>().ToArray();
        var heaviestWeight = weapons.Max(weapon => weapon.Weight);
        var lightestWeight = weapons.Min(weapon => weapon.Weight);
        var leastDamagedWeapon = weapons.OrderByDescending(weapon => weapon.Durability).First();

        using var all = Assert.EnterMultipleScope();
        Assert.That(heaviestWeight, Is.EqualTo(6.2));
        Assert.That(lightestWeight, Is.EqualTo(1.5));
        Assert.That(leastDamagedWeapon.Name, Is.EqualTo("Épée"));
    }

    [Test]
    public void SumReturnsTotalBeneficialPotionDoses()
    {
        var doses = _inventory.Items.OfType<Potion>()
            .Where(potion => !potion.IsHarmful)
            .Sum(potion => potion.Doses);

        Assert.That(doses, Is.EqualTo(6));
    }

    [Test]
    public void AggregateConcatenatesTreasureNamesLikeStringJoin()
    {
        var names = _inventory.Items.OfType<Treasure>().Select(treasure => treasure.Name).ToArray();
        var aggregatedNames = names.Aggregate((result, name) => $"{result},{name}");
        var joinedNames = string.Join(",", names);

        Assert.That(aggregatedNames, Is.EqualTo(joinedNames));
    }

    [Test]
    public void GroupByReturnsTreasureCountByRarity()
    {
        var counts = _inventory.Items.OfType<Treasure>()
            .GroupBy(treasure => treasure.Rarity)
            .ToDictionary(group => group.Key, group => group.Count());

        Assert.That(counts, Is.EqualTo(new Dictionary<TreasureRarity, int>
        {
            [TreasureRarity.Common] = 2,
            [TreasureRarity.Rare] = 2,
            [TreasureRarity.Legendary] = 2
        }));
    }

    [Test]
    public void ToLookupGroupsPotionsAndFindsMaximumPowerByKind()
    {
        var maximumPowerByKind = _inventory.Items.OfType<Potion>()
            .ToLookup(potion => potion.Kind, potion => potion.Power)
            .ToDictionary(group => group.Key, group => group.Max());

        Assert.That(maximumPowerByKind, Is.EqualTo(new Dictionary<PotionKind, int>
        {
            [PotionKind.Healing] = 5,
            [PotionKind.Strength] = 8,
            [PotionKind.Speed] = 3,
            [PotionKind.Poison] = 9
        }));
    }

    [Test]
    public void GroupByAndToDictionaryCountEveryRuntimeItemType()
    {
        var counts = _inventory.Items
            .GroupBy(item => item.GetType())
            .ToDictionary(group => group.Key, group => group.Count());

        Assert.That(counts, Is.EqualTo(new Dictionary<Type, int>
        {
            [typeof(Treasure)] = 6,
            [typeof(Potion)] = 4,
            [typeof(Weapon)] = 3,
            [typeof(Key)] = 2
        }));
    }

    [Test]
    public void WhereOnGroupCountReturnsOnlyRepeatedTreasureNames()
    {
        var duplicateNames = _inventory.Items.OfType<Treasure>()
            .GroupBy(treasure => treasure.Name)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key);

        Assert.That(duplicateNames, Is.EqualTo(new[] { "Rubis" }));
    }

    [Test]
    public void GroupByReturnsRarityTotalsInDescendingValueOrder()
    {
        var totals = _inventory.Items.OfType<Treasure>()
            .GroupBy(treasure => treasure.Rarity)
            .Select(group => new { Rarity = group.Key, Total = group.Sum(treasure => treasure.Value) })
            .OrderByDescending(group => group.Total)
            .Select(group => (group.Rarity, group.Total));

        Assert.That(totals, Is.EqualTo(new[]
        {
            (TreasureRarity.Legendary, 900),
            (TreasureRarity.Rare, 325),
            (TreasureRarity.Common, 121)
        }));
    }

    private static IEnumerable<ICollectable> SampleItems()
    {
        yield return new Treasure("Rubis", 250, TreasureRarity.Rare);
        yield return new Treasure("Couronne", 500, TreasureRarity.Legendary);
        yield return new Treasure("Pièce d'or", 1, TreasureRarity.Common);
        yield return new Treasure("Rubis", 400, TreasureRarity.Legendary);
        yield return new Treasure("Améthyste", 75, TreasureRarity.Rare);
        yield return new Treasure("Saphir", 120, TreasureRarity.Common);
        yield return new Potion(PotionKind.Healing, 5, 2);
        yield return new Potion(PotionKind.Strength, 8, 1);
        yield return new Potion(PotionKind.Speed, 3, 3);
        yield return new Potion(PotionKind.Poison, 9, 2);
        yield return new Weapon("Épée", 20, 10, 3.5);
        yield return new Weapon("Dague", 10, 5, 1.5);
        yield return new Weapon("Marteau", 30, 0, 6.2);
        yield return new Key();
        yield return new Key();
    }
}
