using Microsoft.EntityFrameworkCore;
using PagamentosApi.Data;
using PagamentosApi.Models;

public class UserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    // public class UserResumoDto
    // {
    //     public string UserName { get; set; }
    //     public string Email { get; set; }
    // }

    // public async Task<List<UserResumoDto>> GetResumoAsync()
    // {
    //     return await _context.Users
    //         .Where(u => u.Active)
    //         .Select(u => new UserResumoDto
    //         {
    //             UserName = u.UserName,
    //             Email = u.Email
    //         })
    //         .ToListAsync();
    // }

    // public async Task<List<User>> GetActiveUsersAsync()
    // {
    //     return await _context.Users
    //         .Where(u => u.Active)
    //         .OrderBy(u => u.UserName)
    //         .ToListAsync();
    // }


    //     var usuarios = await _context.Users
    //     .Include(u => u.Pagamentos)
    //     .ToListAsync();
    //     O Include faz joins automaticamente entre as tabelas relacionadas.
}
