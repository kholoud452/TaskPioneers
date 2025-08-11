using TaskBackend.Models;

namespace TaskBackend.Reposatory
{
    public interface IEmpRepo
    {
        public Task<Employee> AddEmployeeAsync(Employee employee);
        public Task<List<Employee>> GetAllEmployeesAsync();
        public Task<Employee> GetByIdAsync(string code);
        public Task Save();
    }
}
