using Project.Models;

public interface IEmployeeRepository
{
    Task<List<Employee>> GetAll();
    Task<Employee> GetById(int id);
    Task Add(Employee employee);
    Task Delete(Employee employee);
    Task Save();
}