namespace Project.DTOs
{
    public class CompanyDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public int Branch { get; set; }
        public List<EmployeeDto> Employees { get; set; }
    }
}