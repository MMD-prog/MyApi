using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Project.DTOs;
using Project.Models;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class EmployeeController : ControllerBase
{
    private readonly IEmployeeService _service;
    private readonly RabbitMqPublisher _publisher;

    public EmployeeController(
        IEmployeeService service,
        RabbitMqPublisher publisher)
    {
        _service = service;
        _publisher = publisher;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var employees = await _service.GetAll();

        var result = employees.Select(e => new EmployeeDto
        {
            Id = e.Id,
            Name = e.Name,
            Salary = e.Salary,
            Dept = e.Dept,
            Bonus = e.CalculateBonus()
        });

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var employee = await _service.GetById(id);

        if (employee == null)
            return NotFound();

        var result = new EmployeeDto
        {
            Id = employee.Id,
            Name = employee.Name,
            Salary = employee.Salary,
            Dept = employee.Dept,
            Bonus = employee.CalculateBonus()
        };

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateEmployeeDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var employee = new Employee
        {
            Name = dto.Name,
            Salary = dto.Salary,
            Dept = dto.Dept,
            CompanyId = dto.CompanyId
        };

        await _service.Add(employee);
        await _service.Save();

        _publisher.SendMessage(
            "employee_queue",
            new { Event = "EmployeeCreated", employee.Id, employee.Name, employee.CompanyId }
        );

        var result = new EmployeeDto
        {
            Id = employee.Id,
            Name = employee.Name,
            Salary = employee.Salary,
            Dept = employee.Dept,
            Bonus = employee.CalculateBonus()
        };

        return CreatedAtAction(nameof(Get), new { id = employee.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] CreateEmployeeDto dto)
    {
        var employee = await _service.GetById(id);

        if (employee == null)
            return NotFound();

        employee.Name = dto.Name;
        employee.Salary = dto.Salary;
        employee.Dept = dto.Dept;
        employee.CompanyId = dto.CompanyId;

        await _service.Update(employee); // invalidates cache
        await _service.Save();

        _publisher.SendMessage(
            "employee_queue",
            new { Event = "EmployeeUpdated", employee.Id, employee.Name }
        );

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var employee = await _service.GetById(id);

        if (employee == null)
            return NotFound();

        await _service.Delete(employee);
        await _service.Save();

        _publisher.SendMessage(
            "employee_queue",
            new { Event = "EmployeeDeleted", employee.Id, employee.Name }
        );

        return NoContent();
    }
}
