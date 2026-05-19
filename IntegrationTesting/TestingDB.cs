using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Project.Enums;
using Project.Models;

public class TestingDB : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            // 1. Swap SQL Server → in-memory database
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.AddDbContext<AppDbContext>(options =>
                options.UseInMemoryDatabase("TestDb"));

            // 2. Replace real RabbitMqPublisher with a no-op fake.
            //    Must remove BEFORE adding, otherwise both are registered.
            services.RemoveAll<RabbitMqPublisher>();
            services.AddSingleton<RabbitMqPublisher, FakeRabbitMqPublisher>();

            // 3. Remove background services (would try to send real emails)
            services.RemoveAll<IHostedService>();

            // 4. Seed the database
            var sp = services.BuildServiceProvider();
            using var scope = sp.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            db.Database.EnsureDeleted();
            db.Database.EnsureCreated();

            var company = new Company
            {
                Name = "Seed Company",
                Location = "Irbid",
                Description = "Seed Data",
                Branch = 1
            };
            db.Companies.Add(company);
            db.SaveChanges();

            db.Employees.Add(new Employee
            {
                Name = "Mousa",
                Salary = 1000,
                Dept = Department.IT,
                CompanyId = company.Id
            });
            db.SaveChanges();
        });
    }
}

/// <summary>
/// No-op RabbitMQ publisher for integration tests.
/// Uses the protected base constructor so no TCP connection is attempted.
/// </summary>
public class FakeRabbitMqPublisher : RabbitMqPublisher
{
    // Calls the protected no-arg base ctor — zero network activity
    public FakeRabbitMqPublisher() : base() { }

    public override void SendMessage(string queue, object message)
    {
        // Intentionally do nothing during tests
    }
}
