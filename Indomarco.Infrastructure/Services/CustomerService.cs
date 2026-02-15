using Indomarco.Domain.Entities;
using Indomarco.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Indomarco.Infrastructure.Services
{
    public class CustomerService
    {
        private readonly ApplicationDbContext _context;

        public CustomerService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Customer>> GetAllAsync()
        {
            return await _context.Customers.ToListAsync();
        }

        public async Task<Customer?> GetByIdAsync(int id)
        {
            return await _context.Customers.FirstOrDefaultAsync(x => x.CustomerId == id);
        }

        public async Task<Customer> CreateAsync(Customer customer)
        {
            customer.CreatedAt = DateTime.UtcNow;
            customer.ModifiedAt = null;
            customer.ModifiedBy = null;

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            return customer;
        }


        public async Task UpdateAsync(Customer customer)
        {
            var existingCustomer = await _context.Customers.FirstOrDefaultAsync(x => x.CustomerId == customer.CustomerId);

            if (existingCustomer == null)
                return;

            existingCustomer.CustomerCode = customer.CustomerCode;
            existingCustomer.CustomerName = customer.CustomerName;
            existingCustomer.CustomerAddress = customer.CustomerAddress;

            existingCustomer.ModifiedAt = DateTime.UtcNow;
            existingCustomer.ModifiedBy = customer.ModifiedBy;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return;

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
        }
    }
}
