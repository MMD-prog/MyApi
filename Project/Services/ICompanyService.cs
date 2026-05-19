using Project.Models;

public interface ICompanyService
{
    Task<List<Company>> GetAll();
    Task<Company> GetById(int id);
    Task Add(Company company);
    Task Update(Company company);
    Task Delete(Company company);
    Task Save();
}
