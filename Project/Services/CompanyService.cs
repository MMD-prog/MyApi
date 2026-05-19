using Project.Models;

public class CompanyService : ICompanyService
{
    private readonly ICompanyRepository _repo;
    private readonly ICacheService _cache;

    private const string CacheKey_All = "companies_all";

    public CompanyService(
        ICompanyRepository repo,
        ICacheService cache)
    {
        _repo = repo;
        _cache = cache;
    }

    public async Task<List<Company>> GetAll()
    {
        return await _cache.GetOrCreateAsync(
            CacheKey_All,
            async () => await _repo.GetAll()
        );
    }

    public async Task<Company> GetById(int id)
    {
        return await _cache.GetOrCreateAsync(
            $"company_{id}",
            async () => await _repo.GetById(id)
        );
    }

    public async Task Add(Company company)
    {
        await _repo.Add(company);
        _cache.Remove(CacheKey_All);
    }

    public async Task Update(Company company)
    {
        // Invalidate both the list cache and the individual entry cache
        _cache.Remove(CacheKey_All);
        _cache.Remove($"company_{company.Id}");
    }

    public async Task Delete(Company company)
    {
        await _repo.Delete(company);
        _cache.Remove(CacheKey_All);
        _cache.Remove($"company_{company.Id}");
    }

    public async Task Save()
    {
        await _repo.Save();
    }
}
