using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace TaskBackend.Models
{
    public class EmployeeProperty
    {
        [ForeignKey("employee")]
        public string EmployeeID { get; set; }
        [ForeignKey("Properties")]
        public int PropertyID { get; set; }

        public string? StringValue { get; set; }
        public int? IntgerValue { get; set; }
        public DateTime? DateValue { get; set; }
        public string? DropdownValues { get; set; }
        [JsonIgnore]
        public virtual Employee employee { get; set; }
        [JsonIgnore]
        public virtual AdditionalProperties Properties { get; set; }
    }
}
