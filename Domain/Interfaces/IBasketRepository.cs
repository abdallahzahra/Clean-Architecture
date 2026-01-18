using Domain.Entities;

namespace Domain.Interfaces;

public interface IBasketRepository
{
    Task<Basket?> GetAsync(Guid basketId);
    Task SaveAsync(Basket basket);
}

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(Guid id);
}

public interface IOrderRepository
{
    Task AddAsync(Order order);
}
