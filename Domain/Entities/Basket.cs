namespace Domain.Entities;

public class Basket
{
    private readonly List<BasketItem> _items = new();

    public Guid Id { get; private set; }
    public IReadOnlyCollection<BasketItem> Items => _items.AsReadOnly();

    private Basket() { }

    public Basket(Guid id)
    {
        Id = id;
    }

    public void AddItem(Guid productId, decimal price, int quantity)
    {
        var existingItem = _items.FirstOrDefault(x => x.ProductId == productId);

        if (existingItem is null)
        {
            _items.Add(new BasketItem(productId, price, quantity));
        }
        else
        {
            existingItem.IncreaseQuantity(quantity);
        }
    }

    public void RemoveItem(Guid productId)
    {
        var item = _items.FirstOrDefault(x => x.ProductId == productId);
        if (item != null)
            _items.Remove(item);
    }

    public decimal GetTotalPrice()
        => _items.Sum(i => i.TotalPrice);

    public bool IsEmpty()
        => !_items.Any();
}
