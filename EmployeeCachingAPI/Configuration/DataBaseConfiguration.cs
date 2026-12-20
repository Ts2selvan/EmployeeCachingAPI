using EmployeeCachingAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace EmployeeCachingAPI.Configuration
{
    public static class DataBaseConfiguration
    {
        public static void AddDatabaseConfiguration(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<EmployeeDBContext>(options =>
               options.UseSqlServer(configuration.GetConnectionString("EmployeeDB")));
        }
    }
}
