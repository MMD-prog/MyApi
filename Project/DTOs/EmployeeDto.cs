using Project.Enums;

namespace Project.DTOs;

public class EmployeeDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public double Salary { get; set; }
    public Department Dept { get; set; }
    public double Bonus { get; set; }
}
