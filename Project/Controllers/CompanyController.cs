using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Project.DTOs;
using Project.Models;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class CompanyController : ControllerBase
{
    private readonly ICompanyService _service;
    private readonly RabbitMqPublisher _publisher;

    public CompanyController(
        ICompanyService service,
        RabbitMqPublisher publisher)
    {
        _service = service;
        _publisher = publisher;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var companies = await _service.GetAll();

        var result = companies.Select(c => new CompanyDto
        {
            Id = c.Id,
            Name = c.Name,
            Location = c.Location,
            Branch = c.Branch,
            Employees = c.Employees?
                .Select(e => new EmployeeDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    Salary = e.Salary,
                    Dept = e.Dept,
                    Bonus = e.CalculateBonus()
                })
                .ToList() ?? new List<EmployeeDto>()
        });

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var company = await _service.GetById(id);

        if (company == null)
            return NotFound();

        var result = new CompanyDto
        {
            Id = company.Id,
            Name = company.Name,
            Location = company.Location,
            Branch = company.Branch,
            Employees = company.Employees?
                .Select(e => new EmployeeDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    Salary = e.Salary,
                    Dept = e.Dept,
                    Bonus = e.CalculateBonus()
                })
                .ToList() ?? new List<EmployeeDto>()
        };

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateCompanyDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var company = new Company
        {
            Name = dto.Name,
            Location = dto.Location,
            Description = dto.Description,
            Branch = dto.Branch,
            Employees = new List<Employee>()
        };

        await _service.Add(company);
        await _service.Save();

        _publisher.SendMessage(
            "company_queue",
            new { Event = "CompanyCreated", company.Id, company.Name }
        );

        var result = new CompanyDto
        {
            Id = company.Id,
            Name = company.Name,
            Location = company.Location,
            Branch = company.Branch,
            Employees = new List<EmployeeDto>()
        };

        return CreatedAtAction(nameof(Get), new { id = company.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] CreateCompanyDto dto)
    {
        var company = await _service.GetById(id);

        if (company == null)
            return NotFound();

        company.Name = dto.Name;
        company.Location = dto.Location;
        company.Description = dto.Description;
        company.Branch = dto.Branch;

        await _service.Update(company); // invalidates cache
        await _service.Save();

        _publisher.SendMessage(
            "company_queue",
            new { Event = "CompanyUpdated", company.Id, company.Name }
        );

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var company = await _service.GetById(id);

        if (company == null)
            return NotFound();

        await _service.Delete(company);
        await _service.Save();

        _publisher.SendMessage(
            "company_queue",
            new { Event = "CompanyDeleted", company.Id, company.Name }
        );

        return NoContent();
    }
}
