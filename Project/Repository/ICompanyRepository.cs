using Project.Models;

public interface ICompanyRepository
{
    Task<List<Company>> GetAll();
    Task<Company> GetById(int id);
    Task Add(Company company);
    Task Delete(Company company);
    Task Save();
}
