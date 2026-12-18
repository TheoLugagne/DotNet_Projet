namespace Labyrinth.Items
{
    /// <summary>
    /// Inventory of collectable items for rooms and players.
    /// </summary>
    /// <param name="item">Optional initial item in the inventory.</param>
    public abstract class Inventory(ICollectable? item = null)
    {
        /// <summary>
        /// True if the inventory contains at least one item, false otherwise.
        /// </summary>
        public bool HasItems => _items.Count > 0;

        /// <summary>
        /// Gets the types of the items in the inventory.
        /// </summary>
        public IEnumerable<Type> ItemTypes =>
            _items.Select(collectable => collectable.GetType());

        /// <summary>
        /// Gets the items in the inventory.
        /// </summary>
        public IEnumerable<ICollectable> Items => _items;

        /// <summary>
        /// Places an item in the inventory, removing it from another one.
        /// </summary>
        /// <param name="from">The inventory from which the item is taken.</param>
        /// <param name="nth">The zero-based index of the item to move.</param>
        /// <exception cref="InvalidOperationException">Thrown if the source inventory has no item at the specified index.</exception>
        public void MoveItemFrom(Inventory from, int nth = 0)
        {
            ArgumentNullException.ThrowIfNull(from);
            if (nth < 0 || nth >= from._items.Count)
            {
                throw new InvalidOperationException("No item to take from the source inventory at that index.");
            }

            var item = from._items[nth];
            from._items.RemoveAt(nth);
            _items.Add(item);
        }

        protected List<ICollectable> _items = item is null ? [] : [item];
    }
}
