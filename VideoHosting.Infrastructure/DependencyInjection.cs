using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using VideoHosting.Application.Common.Interfaces;
using VideoHosting.Infrastructure.FileStorage;
using VideoHosting.Infrastructure.Presistence;

namespace VideoHosting.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // Регистрация DbContext
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlite(configuration.GetConnectionString("DefaultConnection"),
                    b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));

            services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());

            // Регистрация файлового хранилища
            services.Configure<LocalFileStorageOptions>(configuration.GetSection("FileStorage"));
            services.AddScoped<IFileStorage, LocalFileStorage>();

            return services;
        }
    }
}
