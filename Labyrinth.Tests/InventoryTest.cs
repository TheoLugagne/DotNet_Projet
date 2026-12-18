using Labyrinth.Items;

namespace LabyrinthTest;

[TestFixture]
public class InventoryTest
{
    [Test]
    public void MoveItemFromMovesTheRequestedItemIntoAnInventoryThatAlreadyHasItems()
    {
        var source = new MyInventory(new FirstItem());
        source.MoveItemFrom(new MyInventory(new SecondItem()));
        source.MoveItemFrom(new MyInventory(new ThirdItem()));
        var destination = new MyInventory(new ThirdItem());

        destination.MoveItemFrom(source, 1);

        using var all = Assert.EnterMultipleScope();
        Assert.That(destination.HasItems, Is.True);
        Assert.That(destination.ItemTypes, Is.EqualTo(new[] { typeof(ThirdItem), typeof(SecondItem) }));
        Assert.That(source.ItemTypes, Is.EqualTo(new[] { typeof(FirstItem), typeof(ThirdItem) }));
    }

    private sealed class FirstItem : ICollectable { }
    private sealed class SecondItem : ICollectable { }
    private sealed class ThirdItem : ICollectable { }
}
