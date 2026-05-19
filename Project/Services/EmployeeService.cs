using Project.Models;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _repo;
    private readonly ICacheService _cache;

    private const string CacheKey_All = "employees_all";

    public EmployeeService(
        IEmployeeRepository repo,
        ICacheService cache)
    {
        _repo = repo;
        _cache = cache;
    }

    public async Task<List<Employee>> GetAll()
    {
        return await _cache.GetOrCreateAsync(
            CacheKey_All,
            async () => await _repo.GetAll()
        );
    }

    public async Task<Employee> GetById(int id)
    {
        return await _cache.GetOrCreateAsync(
            $"employee_{id}",
            async () => await _repo.GetById(id)
        );
    }

    public async Task Add(Employee employee)
    {
        await _repo.Add(employee);
        _cache.Remove(CacheKey_All);
    }

    public async Task Update(Employee employee)
    {
        // Invalidate both the list cache and the individual entry cache
        _cache.Remove(CacheKey_All);
        _cache.Remove($"employee_{employee.Id}");
    }

    public async Task Delete(Employee employee)
    {
        await _repo.Delete(employee);
        _cache.Remove(CacheKey_All);
        _cache.Remove($"employee_{employee.Id}");
    }

    public async Task Save()
    {
        await _repo.Save();
    }
}
