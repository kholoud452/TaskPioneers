using Microsoft.EntityFrameworkCore;
using TaskBackend.Context;
using TaskBackend.Models;

namespace TaskBackend.Reposatory
{
    public class EmpRepo : IEmpRepo
    {
        private readonly EmployeeContext _context;

        public EmpRepo(EmployeeContext context)
        {
            _context = context;
        }

        public async Task<Employee> AddEmployeeAsync(Employee employee)
        {
            await _context.AddAsync(employee);
            await _context.SaveChangesAsync();
            return employee;
        }
        public async Task<List<Employee>> GetAllEmployeesAsync()
        {
            return await _context.Employees.ToListAsync();
        }
        public async Task<Employee> GetByIdAsync(string code)
        {
            return await _context.Employees.FirstOrDefaultAsync(c => c.EmployeeCode == code);
        }
        public async Task Save()
        {
            await _context.SaveChangesAsync();
        }
    }
}
