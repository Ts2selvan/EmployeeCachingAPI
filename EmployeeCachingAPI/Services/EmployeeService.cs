using EmployeeCachingAPI.Models;
using EmployeeCachingAPI.Repositories.Interface;
using Microsoft.Extensions.Caching.Memory;

namespace EmployeeCachingAPI.Services
{
    public class EmployeeService
    {
        private readonly IEmployeeRepository _repository;
        private readonly IMemoryCache _cache;

        public EmployeeService(IEmployeeRepository repository , IMemoryCache cache)
        {
            _repository = repository;
            _cache = cache;
        }

        public async Task<List<Employee>> GetEmployeesAsync()
        {
            List<Employee>? employees;
            if (_cache.TryGetValue("employees", out employees))
            {
                Console.WriteLine("CACHE HIT - Data from Memory");
                return employees!;
            }
            Console.WriteLine("CACHE MISS - Fetching from Database");
            employees = await _repository.GetEmployeesAsync();
            _cache.Set("employees",employees,TimeSpan.FromMinutes(5));
            Console.WriteLine("DATA STORED IN CACHE");
            return employees;
        }
        public async Task AddEmployeeAsync(Employee employee)
        {
            await _repository.AddEmployeeAsync(employee);
            _cache.Remove("employees");
        }
        public async Task<Employee?> GetEmployeeByIdAsync(int id)
        {
            return await _repository.GetEmployeeByIdAsync(id);
        }

        public async Task UpdateEmployeeAsync(Employee employee)
        {
            await _repository.UpdateEmployeeAsync(employee);
            _cache.Remove("employees");
        }

        public async Task DeleteEmployeeAsync(int id)
        {
            await _repository.DeleteEmployeeAsync(id);
            _cache.Remove("employees");
        }
    }
}
