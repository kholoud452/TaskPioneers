using TaskBackend.DTO;
using TaskBackend.Models;

namespace TaskBackend.Services
{
    public interface IEmployeeService
    {
        public Task<Employee> AddEmployeeAsync(EmpDto empFromRequest);
        public Task<List<GetAllEmployeesDTO>> GetAllEmployyesAsync();
        public Task<List<AdditionalProperties>> GetAllAdditionalPropertiesAsync();
        public Task<Employee> GetByIdAsync(string code);

    }
}
