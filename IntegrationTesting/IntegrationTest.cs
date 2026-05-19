using System.Net;
using System.Net.Http.Json;
using Xunit;
using Project.DTOs;
using Project.Enums;

public class IntegrationTest : IClassFixture<TestingDB>
{
    private readonly HttpClient _client;
    private readonly AuthTestHelper _authHelper;

    public IntegrationTest(TestingDB factory)
    {
        _client = factory.CreateClient();
        _authHelper = new AuthTestHelper(_client);
    }

    [Fact]
    public async Task GetCompanies_ReturnsOk()
    {
        var client = await _authHelper.GetAuthenticatedClient();
        var response = await client.GetAsync("/api/company");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task CreateCompany_ReturnsCreated()
    {
        var client = await _authHelper.GetAuthenticatedClient();

        var dto = new CreateCompanyDto
        {
            Name = "New Company",
            Location = "Amman",
            Description = "Testing",
            Branch = 2
        };

        var response = await client.PostAsJsonAsync("/api/company", dto);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task DeleteCompany_ReturnsNoContent()
    {
        var client = await _authHelper.GetAuthenticatedClient();

        var dto = new CreateCompanyDto
        {
            Name = "Delete Me Company",
            Location = "Amman",
            Description = "Testing",
            Branch = 2
        };

        var createResponse = await client.PostAsJsonAsync("/api/company", dto);
        createResponse.EnsureSuccessStatusCode();

        var company = await createResponse.Content.ReadFromJsonAsync<CompanyDto>();

        var deleteResponse = await client.DeleteAsync($"/api/company/{company!.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode); // 204
    }

    [Fact]
    public async Task GetEmployees_ReturnsOk()
    {
        var client = await _authHelper.GetAuthenticatedClient();
        var response = await client.GetAsync("/api/employee");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task CreateEmployee_ReturnsCreated()
    {
        var client = await _authHelper.GetAuthenticatedClient();

        var companyDto = new CreateCompanyDto
        {
            Name = "Test Company",
            Location = "Irbid",
            Description = "Testing",
            Branch = 1
        };

        var companyResponse = await client.PostAsJsonAsync("/api/company", companyDto);
        companyResponse.EnsureSuccessStatusCode();
        var company = await companyResponse.Content.ReadFromJsonAsync<CompanyDto>();

        var employeeDto = new CreateEmployeeDto
        {
            Name = "Ahmad",
            Salary = 1500,
            Dept = Department.IT,
            CompanyId = company!.Id
        };

        var response = await client.PostAsJsonAsync("/api/employee", employeeDto);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task DeleteEmployee_ReturnsNoContent()
    {
        var client = await _authHelper.GetAuthenticatedClient();

        var companyDto = new CreateCompanyDto
        {
            Name = "Delete Employee Company",
            Location = "Amman",
            Description = "Testing",
            Branch = 2
        };

        var companyResponse = await client.PostAsJsonAsync("/api/company", companyDto);
        companyResponse.EnsureSuccessStatusCode();
        var company = await companyResponse.Content.ReadFromJsonAsync<CompanyDto>();

        var employeeDto = new CreateEmployeeDto
        {
            Name = "Delete Me",
            Salary = 1000,
            Dept = Department.IT,
            CompanyId = company!.Id
        };

        var createEmpResponse = await client.PostAsJsonAsync("/api/employee", employeeDto);
        createEmpResponse.EnsureSuccessStatusCode();
        var employee = await createEmpResponse.Content.ReadFromJsonAsync<EmployeeDto>();

        var deleteResponse = await client.DeleteAsync($"/api/employee/{employee!.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
    }
}
