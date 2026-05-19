using Project.Models;

public interface IEmployeeService
{
    Task<List<Employee>> GetAll();
    Task<Employee> GetById(int id);
    Task Add(Employee employee);
    Task Update(Employee employee);
    Task Delete(Employee employee);
    Task Save();
}
