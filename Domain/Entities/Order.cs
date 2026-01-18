namespace Domain.Entities;

public class Order
{
    public Guid Id { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public decimal TotalPrice { get; private set; }

    private Order() { }

    public Order(decimal totalPrice)
    {
        if (totalPrice <= 0)
            throw new ArgumentException("Order total must be greater than zero");

        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        TotalPrice = totalPrice;
    }
}
