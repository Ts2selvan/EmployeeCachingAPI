using EmployeeCachingAPI.Repositories;
using EmployeeCachingAPI.Repositories.Interface;
using EmployeeCachingAPI.Services;

namespace EmployeeCachingAPI.Configuration
{
    public static class ServiceConfiguration
    {
        public static void AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            services.AddScoped<EmployeeService>();
        }
    }
}
