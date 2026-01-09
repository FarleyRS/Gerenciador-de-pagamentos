using Microsoft.EntityFrameworkCore;
using PagamentosApi.Data;
using PagamentosApi.DTOs;
using PagamentosApi.Models;
using PagamentosApi.Models.Utils;

public class CustomerService
{
    private readonly AppDbContext _context;

    public CustomerService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CustomerResponseDto> CreateAsync(CustomerDto dto)
    {
        var address = new Address
        {
            Street = dto.Street,
            City = dto.City,
            State = dto.State,
            ZipCode = dto.ZipCode
        };

        var customer = new Customer
        {
            Name = dto.Name,
            Email = dto.Email,
            Phone = dto.Phone,
            Cpf = dto.Cpf,
            Cnpj = dto.Cnpj,
            Address = address,
            Created = DateTime.UtcNow,
            Updated = DateTime.UtcNow
        };

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        return new CustomerResponseDto
        {
            Id = customer.Id,
            Name = customer.Name,
            Email = customer.Email,
            Phone = customer.Phone,
            Cpf = customer.Cpf,
            Cnpj = customer.Cnpj,
            Address = customer.Address
        };
    }

    public async Task<Customer?> GetByIdAsync(int id)
    {
        return await _context.Customers
            .Include(c => c.Address)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<IEnumerable<CustomerResponseDto>> GetAllAsync()
    {
        var customers = await _context.Customers
            .Include(x => x.Address)
            .ToListAsync();

        return customers.Select(c => new CustomerResponseDto
        {
            Id = c.Id,
            Name = c.Name,
            Email = c.Email,
            Phone = c.Phone,
            Cpf = c.Cpf,
            Cnpj = c.Cnpj,
            Address = c.Address
        });
    }

    public async Task<CustomerResponseDto?> UpdateAsync(int id, CustomerDto dto)
    {
        var customer = await _context.Customers
            .Include(c => c.Address)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (customer == null)
            return null;

        // Atualiza Customer
        customer.Name = dto.Name;
        customer.Email = dto.Email;
        customer.Phone = dto.Phone;
        customer.Cpf = dto.Cpf;
        customer.Cnpj = dto.Cnpj;
        customer.Updated = DateTime.UtcNow;

        // Atualiza Address
        customer.Address.Street = dto.Street;
        customer.Address.City = dto.City;
        customer.Address.State = dto.State;
        customer.Address.ZipCode = dto.ZipCode;

        await _context.SaveChangesAsync();

        return new CustomerResponseDto
        {
            Id = customer.Id,
            Name = customer.Name,
            Email = customer.Email,
            Phone = customer.Phone,
            Cpf = customer.Cpf,
            Cnpj = customer.Cnpj,
            Address = customer.Address
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var customer = await _context.Customers
            .Include(c => c.Address)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (customer == null)
            return false;

        _context.Addresses.Remove(customer.Address);
        _context.Customers.Remove(customer);

        await _context.SaveChangesAsync();

        return true;
    }
}
