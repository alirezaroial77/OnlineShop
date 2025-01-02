using Microsoft.AspNetCore.Identity;

namespace OnlineShop.Web.Identity;

public class RoleSeeder : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<RoleSeeder> _logger;

    public RoleSeeder(IServiceProvider serviceProvider, ILogger<RoleSeeder> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await using var scope = _serviceProvider.CreateAsyncScope();
        try
        {
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            string[] RoleList = { "User", "Admin"};
            foreach (string item in RoleList)
            {
                if (!await roleManager.RoleExistsAsync(item))
                {
                    var Role = new IdentityRole(item);
                    await roleManager.CreateAsync(Role);
                }
            }
        }
        catch (Exception e)
        {
            _logger.LogError(e, e.Message);
            throw;
        }
    }
}