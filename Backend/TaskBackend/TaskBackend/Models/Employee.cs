using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace TaskBackend.Models
{
    public class Employee
    {
        [Required]

        public string Name { get; set; }
        [Key]
        [Required]
        public string EmployeeCode { get; set; }
        [JsonIgnore]
        public virtual ICollection<EmployeeProperty> EmployeeProperties { get; set; }
    }
}
