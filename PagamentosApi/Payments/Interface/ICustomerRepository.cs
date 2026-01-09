using PagamentosApi.Models;

public interface ICustomerRepository
{
    Task<Customer> AddAsync(Customer customer);
    Task<Customer?> GetByIdAsync(int id);
    Task<IEnumerable<Customer>> GetAllAsync(int page, int pageSize);
    Task UpdateAsync(Customer customer);
    Task DeleteAsync(Customer customer);
    Task SaveAsync();
}
