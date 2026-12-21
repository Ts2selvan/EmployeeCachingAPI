using EmployeeCachingAPI.Models;
using EmployeeCachingAPI.Repositories.Interface;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;

namespace EmployeeCachingAPI.Services
{
    public class EmployeeService
    {
        private readonly IEmployeeRepository _repository;
        private readonly IDistributedCache _cache;

        public EmployeeService(IEmployeeRepository repository , IDistributedCache cache)
        {
            _repository = repository;
            _cache = cache;
        }

        public async Task<List<Employee>> GetEmployeesAsync()
        {
            var cachedData = await _cache.GetStringAsync("employees");
            if (cachedData!=null)
            {
                Console.WriteLine("CACHE HIT - Data from Memory");
                return JsonSerializer.Deserialize <List<Employee>>(cachedData);
            }
            Console.WriteLine("CACHE MISS - Fetching from Database");
            var employees = await _repository.GetEmployeesAsync();
            var jsonData=JsonSerializer.Serialize(employees);
            _cache.SetStringAsync("employees",jsonData,new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow=TimeSpan.FromMinutes(5)});
            Console.WriteLine("DATA STORED IN CACHE");
            return employees;
        }
        public async Task AddEmployeeAsync(Employee employee)
        {
            await _repository.AddEmployeeAsync(employee);
            await _cache.RemoveAsync("employees");
        }
        public async Task<Employee?> GetEmployeeByIdAsync(int id)
        {
            return await _repository.GetEmployeeByIdAsync(id);
        }

        public async Task UpdateEmployeeAsync(Employee employee)
        {
            await _repository.UpdateEmployeeAsync(employee);
            await _cache.RemoveAsync("employees");
        }

        public async Task DeleteEmployeeAsync(int id)
        {
            await _repository.DeleteEmployeeAsync(id);
            await _cache.RemoveAsync("employees");
        }
    }
}
