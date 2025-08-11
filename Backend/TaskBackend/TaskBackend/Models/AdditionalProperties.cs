using System.Text.Json.Serialization;

namespace TaskBackend.Models
{
    public enum PropertyType
    {
        String,
        Integer,
        Date,
        Dropdown
    }
    public class AdditionalProperties
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public PropertyType Type { get; set; }
        public bool IsRequierd { get; set; }
        public string DropdownListAsJson { get; set; }
        [JsonIgnore]
        public virtual ICollection<EmployeeProperty> EmployeeProperties { get; set; } = new List<EmployeeProperty>();
    }
}
