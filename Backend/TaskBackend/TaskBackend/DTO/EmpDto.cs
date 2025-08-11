namespace TaskBackend.DTO
{
    public class EmpDto
    {
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public List<AdditionalPropertiesDTO> AdditionalProperties { get; set; } = new List<AdditionalPropertiesDTO>();

        [System.Text.Json.Serialization.JsonPropertyName("employeePropertiesValues")]
        public Dictionary<string, object> EmployeePropertiesValues { get; set; } = new Dictionary<string, object>();
    }
}
