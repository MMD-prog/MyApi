using Project.Enums;
using Project.Models;

namespace Project.Models;

public class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }
    public double Salary { get; set; }
    public Department Dept { get; set; }

    public int CompanyId { get; set; }
    public Company Company { get; set; }

    public double CalculateBonus()
    {
        return Salary * 0.1;
    }
}
