using Xunit;
using Moq;
using Project.Models;

public class CompanyServiceTests
{
    [Fact]
    public async Task GetAll_ReturnsCompanies()
    {
        var companies = new List<Company>
        {
            new Company
            {
                Id = 1,
                Name = "Test",
                Location = "Test",
                Description = "Test",
                Branch = 1,
                Employees = new List<Employee>()
            }
        };

        var repoMock = new Mock<ICompanyRepository>();

        repoMock.Setup(r => r.GetAll())
                .ReturnsAsync(companies);

        var cacheMock = new Mock<ICacheService>();

        cacheMock.Setup(c => c.GetOrCreateAsync(
                It.IsAny<string>(),
                It.IsAny<Func<Task<List<Company>>>>(),
                It.IsAny<TimeSpan?>()
            ))
            .ReturnsAsync(companies);

        var service = new CompanyService(repoMock.Object, cacheMock.Object);

        var result = await service.GetAll();

        Assert.Single(result);
        Assert.Equal("Test", result.First().Name);
    }
}