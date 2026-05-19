using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace Project.Models;


public class Company
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; }

    public string Location { get; set; }
    public string Description { get; set; }
    public int Branch { get; set; }

    public List<Employee> Employees { get; set; } = new List<Employee>();

    public Company(){ }
    public Company(string name, string location, string description, int branch)
    {
        Name = name;
        Location = location;
        Description = description;
        Branch = branch;
    }
}
