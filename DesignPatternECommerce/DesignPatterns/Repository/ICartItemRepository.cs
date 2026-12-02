using DesignPatternECommerce.Entities;

namespace DesignPatternECommerce.DesignPatterns.Repository
{
    public interface ICartItemRepository
    {
        Task<List<CartItem>> GetAllAsync();
        Task<CartItem?> GetByIdAsync(int id);
        Task AddAsync(CartItem cartItem);
        void Update(CartItem cartItem);
        void Delete(CartItem cartItem);
    }
}
