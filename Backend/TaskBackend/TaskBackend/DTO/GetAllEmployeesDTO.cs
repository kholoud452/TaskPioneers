using TaskBackend.Models;

namespace TaskBackend.DTO
{
    public class GetAllEmployeesDTO
    {
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public List<AdditionalProperties> AdditionalProperties { get; set; } = new List<AdditionalProperties>();
        public List<EmployeeProperty> EmployeeProperties { get; set; } = new List<EmployeeProperty> { };
    }
}
