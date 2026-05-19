using Project.Enums;

namespace Project.DTOs;

public class CreateEmployeeDto
{
    public string Name { get; set; }
    public double Salary { get; set; }
    public Department Dept { get; set; }
    public int CompanyId { get; set; }
}
