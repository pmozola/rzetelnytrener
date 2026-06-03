using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ReliableCoach.Application.Infrastructure;

namespace ReliableCoach.Application.IoC;

public static class ReliableCoachApplicationIoC
{
    public static IServiceCollection AddReliableCoachApplication(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddMediatR(x 
            => x.RegisterServicesFromAssembly(typeof(ReliableCoachApplicationIoC).Assembly));
        services.AddDbContext<CoachDbContext>(options =>
            options.UseInMemoryDatabase("ReliableCoachDb"));
        return services;
    }
}