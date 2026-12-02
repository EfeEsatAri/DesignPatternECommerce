using DesignPatternECommerce.Context;
using DesignPatternECommerce.DesignPatterns.Repository;
using DesignPatternECommerce.Entities;
using Microsoft.EntityFrameworkCore;

namespace DesignPatternECommerce.Repositories 
{
    public class CartItemRepository : ICartItemRepository
    {
        private readonly AppDbContext _context; 

        public CartItemRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<CartItem>> GetAllAsync()
        {
            return await _context.CartItems.ToListAsync();
        }

        public async Task<CartItem?> GetByIdAsync(int id)
        {
            return await _context.CartItems.FindAsync(id);
        }

        public async Task AddAsync(CartItem cartItem)
        {
            await _context.CartItems.AddAsync(cartItem);
        }

        public void Update(CartItem cartItem)
        {
            _context.CartItems.Update(cartItem);
        }

        public void Delete(CartItem cartItem)
        {
            _context.CartItems.Remove(cartItem);
        }
    }
}