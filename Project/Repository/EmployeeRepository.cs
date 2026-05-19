using Microsoft.EntityFrameworkCore;
using Project.Models;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly AppDbContext _context;

    public EmployeeRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Employee>> GetAll()
    {
        return await _context.Employees
            .Include(e => e.Company)
            .ToListAsync();
    }

    public async Task<Employee> GetById(int id)
    {
        return await _context.Employees
            .Include(e => e.Company)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task Add(Employee employee)
    {
        await _context.Employees.AddAsync(employee);
    }

    // Remove is synchronous - no need for async
    public Task Delete(Employee employee)
    {
        _context.Employees.Remove(employee);
        return Task.CompletedTask;
    }

    public async Task Save()
    {
        await _context.SaveChangesAsync();
    }
}
