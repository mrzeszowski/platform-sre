using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
using Testcontainers.PostgreSql;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Platform.SRE.Api;
using Platform.SRE;
using Platform.SRE.Api.ErrorBudgets;
using Platform.SRE.ErrorBudgets;

namespace Platform.SRE.Integration.Tests;

public class ErrorBudgetWindowEndpointsTests : IAsyncLifetime
{
    private readonly PostgreSqlContainer _pgContainer;
    private readonly WebApplicationFactory<Program> _factory;
    private HttpClient _client;

    public ErrorBudgetWindowEndpointsTests()
    {
        _pgContainer = new PostgreSqlBuilder()
            .WithDatabase("sre-db")
            .WithUsername("postgres")
            .WithPassword("postgres")
            .Build();

        _factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    // Replace AppContext with test DB
                    var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<AppContext>));
                    if (descriptor != null)
                        services.Remove(descriptor);
                    
                    services.AddDbContext<AppContext>(options =>
                        options.UseNpgsql(_pgContainer.GetConnectionString()));
                });
            });
        
        _client = _factory.CreateClient();
    }

    public async Task InitializeAsync()
    {
        await _pgContainer.StartAsync();
        
        using var scope = _factory.Services.CreateScope();
        
        var db = scope.ServiceProvider.GetRequiredService<AppContext>();
        await db.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        _client.Dispose();
        
        if (_factory is IAsyncDisposable asyncDisposable)
        {
            await _factory.DisposeAsync();    
        }
        
        await _pgContainer.DisposeAsync();
    }

    [Fact]
    public async Task OpenErrorBudgetWindow_ReturnsOk()
    {
        // Arrange
        var openRequest = new OpenErrorBudgetWindowRequest
        {
            ServiceId = Guid.NewGuid(),
            SloTarget = 0.95,
            Length = TimeSpan.FromDays(30),
            ErrorBudget = TimeSpan.FromMinutes(45),
            StartUtc = DateTime.UtcNow
        };
        
        // Act
        var openResponse = await _client.PostAsJsonAsync("/error-budget-window/open", openRequest);
        
        // Assert
        openResponse.EnsureSuccessStatusCode();
        var openedWindow = await FindErrorBudgetWindow(openRequest.ServiceId);

        Assert.NotNull(openedWindow);
        Assert.NotNull(openedWindow);
        Assert.Equal(openRequest.ServiceId, openedWindow.ServiceId);
        Assert.Equal(openRequest.SloTarget, openedWindow.SloTarget);
        Assert.Equal(openRequest.Length, openedWindow.EndUtc - openedWindow.StartUtc);
        Assert.Equal(openRequest.ErrorBudget, openedWindow.Budget);
        Assert.Equal(openRequest.StartUtc, openedWindow.StartUtc, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public async Task CloseErrorBudgetWindow_ReturnsOk()
    {
        // Arrange
        var openRequest = new OpenErrorBudgetWindowRequest
        {
            ServiceId = Guid.NewGuid(),
            SloTarget = 0.95,
            Length = TimeSpan.FromDays(30),
            ErrorBudget = TimeSpan.FromMinutes(45),
            StartUtc = DateTime.UtcNow
        };
        var openResponse = await _client.PostAsJsonAsync("/error-budget-window/open", openRequest);
        openResponse.EnsureSuccessStatusCode();

        var openedWindow = await FindErrorBudgetWindow(openRequest.ServiceId);

        Assert.NotNull(openedWindow);
        
        var closeRequest = new CloseErrorBudgetWindowRequest { Id = openedWindow.Id, };
        
        // Act
        var closeResponse = await _client.PostAsJsonAsync("/error-budget-window/close", closeRequest);
        
        // Assert
        closeResponse.EnsureSuccessStatusCode();
        var closedWindow = await FindErrorBudgetWindow(openRequest.ServiceId);
        
        Assert.NotNull(closedWindow);
        Assert.Equal(WindowState.Closed, closedWindow.State);
    }

    private async Task<ErrorBudgetWindow?> FindErrorBudgetWindow(Guid serviceId)
    {
        await using var scope = _factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppContext>();
        
        return await dbContext
            .Set<ErrorBudgetWindow>()
            .SingleOrDefaultAsync(x => x.ServiceId == serviceId, CancellationToken.None);
    }
}
