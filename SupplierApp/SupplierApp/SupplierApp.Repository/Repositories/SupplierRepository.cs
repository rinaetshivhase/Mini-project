using Microsoft.EntityFrameworkCore;
using SupplierApp.Repository.Data;
using SupplierApp.Repository.Models;

namespace SupplierApp.Repository.Repositories;

public class SupplierRepository : ISupplierRepository
{
    private readonly AppDbContext _context;

    public SupplierRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Supplier>> GetAllAsync()
        => await _context.Suppliers.OrderBy(s => s.Name).ToListAsync();

    public async Task<Supplier?> GetByIdAsync(int id)
        => await _context.Suppliers.FindAsync(id);

    public async Task<IEnumerable<Supplier>> SearchByNameAsync(string name)
        => await _context.Suppliers
            .Where(s => EF.Functions.Like(s.Name, $"%{name}%"))
            .OrderBy(s => s.Name)
            .ToListAsync();

    public async Task<Supplier> AddAsync(Supplier supplier)
    {
        supplier.CreatedAt = DateTime.UtcNow;
        _context.Suppliers.Add(supplier);
        await _context.SaveChangesAsync();
        return supplier;
    }

    public async Task<Supplier?> UpdateAsync(int id, Supplier updated)
    {
        var existing = await _context.Suppliers.FindAsync(id);
        if (existing is null) return null;

        existing.Name        = updated.Name;
        existing.TelephoneNo = updated.TelephoneNo;
        existing.UpdatedAt   = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var supplier = await _context.Suppliers.FindAsync(id);
        if (supplier is null) return false;

        _context.Suppliers.Remove(supplier);
        await _context.SaveChangesAsync();
        return true;
    }
}
