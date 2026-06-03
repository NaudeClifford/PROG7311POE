using GLMS.API.Services;
using GLMS.Shared.Enums;
using GLMS.Tests.Auth;
using GLMS.Tests.Services;
using GLMSAPI;
using GLMSAPI.Data;
using GLMSAPI.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace GLMS.Tests.Factory;

public class ApiFactory : WebApplicationFactory<Program>
{
    private readonly string _dbName = Guid.NewGuid().ToString();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {

            services.RemoveAll(typeof(DbContextOptions<AppDbContext>));
            services.RemoveAll(typeof(AppDbContext));

            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseInMemoryDatabase(_dbName);
            });
        });

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll(typeof(IAuthenticationSchemeProvider));

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = "Test";
                options.DefaultChallengeScheme = "Test";
            })
            .AddScheme<AuthenticationSchemeOptions, FakeAuthHandler>("Test", _ => { });

            services.PostConfigure<AuthenticationOptions>(options =>
            {
                options.DefaultAuthenticateScheme = "Test";
                options.DefaultChallengeScheme = "Test";
                options.DefaultScheme = "Test";
            });

            services.AddScoped<IClientAuthorizationService, FakeClientAuthService>();
            services.AddAuthorization();

        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        
            var host = base.CreateHost(builder);

            using var scope = host.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        Seed(db, roleManager);

            return host;
    }

    private void Seed(AppDbContext db, RoleManager<IdentityRole> roleManager)
    {

        db.Database.EnsureDeleted();
        db.Database.EnsureCreated();

        if (!roleManager.RoleExistsAsync("Client").Result)
            roleManager.CreateAsync(new IdentityRole("Client")).Wait();

        if (!roleManager.RoleExistsAsync("Admin").Result)
            roleManager.CreateAsync(new IdentityRole("Admin")).Wait();


        if (!db.Clients.Any())
        {
            db.Clients.Add(new Client
            {
                Id = 1,
                UserId = "test-user-id",
                Name = "Test Company"
            });
        }

        if (!db.Contracts.Any())
        {
            db.Contracts.AddRange(
                new Contract
                {
                    Id = 1,
                    ClientId = 1,
                    StartDate = DateTime.UtcNow,
                    EndDate = DateTime.UtcNow.AddDays(30),
                    Status = ContractStatus.Active,
                    DateCreated = DateTime.UtcNow
                },
                new Contract
                {
                    Id = 2,
                    ClientId = 1,
                    StartDate = DateTime.UtcNow.AddMonths(-2),
                    EndDate = DateTime.UtcNow.AddDays(-1),
                    Status = ContractStatus.Expired,
                    DateCreated = DateTime.UtcNow
                }
            );
        }
        if (!db.ServiceRequests.Any())
        {
            db.ServiceRequests.Add(new ServiceRequest
            {
                Id = 1,
                ContractId = 1,
                Status = RequestStatus.Draft,
                UploadedAt = DateTime.UtcNow,
                Name = "Test SR"
            });
        }

        db.SaveChanges();
    }
}