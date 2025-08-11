using TaskBackend.Models;

namespace TaskBackend.DTO
{
    public class AdditionalPropertiesDTO
    {
        public string Name { get; set; }
        public PropertyType Type { get; set; }
        public bool IsRequierd { get; set; }
        public List<string> DropdownOptions { get; set; } = new List<string>();
    }
}
