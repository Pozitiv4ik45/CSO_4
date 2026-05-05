using Microsoft.EntityFrameworkCore;
using TeaWebApi.Data;
using TeaWebApi.Models;

namespace TeaWebApi.Services;

public class TeaService : ITeaService
{
    private readonly AppDbContext _context;

    public TeaService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Tea>> GetAllTeasAsync()
    {
        return await _context.Teas.ToListAsync();
    }
}