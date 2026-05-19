using Microsoft.EntityFrameworkCore;
using Project.Models;

public class CompanyRepository : ICompanyRepository
{
    private readonly AppDbContext _context;

    public CompanyRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Company>> GetAll()
    {
        return await _context.Companies
            .Include(c => c.Employees)
            .ToListAsync();
    }

    public async Task<Company> GetById(int id)
    {
        return await _context.Companies
            .Include(c => c.Employees)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task Add(Company company)
    {
        await _context.Companies.AddAsync(company);
    }

    // Remove is synchronous - no need for async
    public Task Delete(Company company)
    {
        _context.Companies.Remove(company);
        return Task.CompletedTask;
    }

    public async Task Save()
    {
        await _context.SaveChangesAsync();
    }
}
