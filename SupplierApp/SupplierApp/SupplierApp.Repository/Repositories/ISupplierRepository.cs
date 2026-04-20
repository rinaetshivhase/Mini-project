using SupplierApp.Repository.Models;

namespace SupplierApp.Repository.Repositories;

public interface ISupplierRepository
{
    Task<IEnumerable<Supplier>> GetAllAsync();
    Task<Supplier?> GetByIdAsync(int id);
    Task<IEnumerable<Supplier>> SearchByNameAsync(string name);
    Task<Supplier> AddAsync(Supplier supplier);
    Task<Supplier?> UpdateAsync(int id, Supplier supplier);
    Task<bool> DeleteAsync(int id);
}
