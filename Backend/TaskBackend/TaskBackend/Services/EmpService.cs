using System.Text.Json;
using TaskBackend.DTO;
using TaskBackend.Models;
using TaskBackend.Reposatory;

namespace TaskBackend.Services
{
    public class EmpService : IEmployeeService
    {
        private readonly IEmpRepo _empRepo;
        private readonly IAdditionalPropertiesRepo _propertiesRepo;

        public EmpService(IEmpRepo empRepo, IAdditionalPropertiesRepo propertiesRepo)
        {
            _empRepo = empRepo;
            _propertiesRepo = propertiesRepo;
        }

        public async Task<Employee> AddEmployeeAsync(EmpDto empFromRequest)
        {
            if (empFromRequest == null)
                throw new ArgumentNullException(nameof(empFromRequest), "Employee data cannot be null");

            if (string.IsNullOrWhiteSpace(empFromRequest.EmployeeCode))
                throw new ArgumentException("Employee Code is required", nameof(empFromRequest.EmployeeCode));

            if (string.IsNullOrWhiteSpace(empFromRequest.EmployeeName))
                throw new ArgumentException("Employee Name is required", nameof(empFromRequest.EmployeeName));

            var newEmp = new Employee()
            {
                EmployeeCode = empFromRequest.EmployeeCode,
                Name = empFromRequest.EmployeeName,
                EmployeeProperties = new List<EmployeeProperty>()
            };


            foreach (var additionalProp in empFromRequest.AdditionalProperties)
            {
                if (await _propertiesRepo.IsPropertyExist(additionalProp.Name) != null)
                {
                    throw new InvalidOperationException($"'{additionalProp.Name}' already exists");
                }
                else
                {
                    var additionalProperties = new AdditionalProperties()
                    {
                        Name = additionalProp.Name,
                        Type = additionalProp.Type,
                        IsRequierd = additionalProp.IsRequierd,
                        DropdownListAsJson = additionalProp.Type == PropertyType.Dropdown
                            ? JsonSerializer.Serialize(additionalProp.DropdownOptions)
                            : string.Empty
                    };
                    await _propertiesRepo.AddAdditionalPropertyAsync(additionalProperties);
                }
            }

            await _propertiesRepo.Save();


            foreach (var propValue in empFromRequest.EmployeePropertiesValues)
            {
                var additionProp = await _propertiesRepo.IsPropertyExist(propValue.Key);
                if (additionProp == null)
                {
                    throw new InvalidOperationException($"Property '{propValue.Key}' does not exist");
                }

                object? rawValue = propValue.Value;
                string? stringVal = null;
                int? intVal = null;
                DateTime? dateVal = null;


                if (rawValue is JsonElement jsonElement)
                {
                    if (additionProp.Type == PropertyType.String || additionProp.Type == PropertyType.Dropdown)
                    {
                        stringVal = jsonElement.ValueKind != JsonValueKind.Null ? jsonElement.GetString() : null;
                    }
                    else if (additionProp.Type == PropertyType.Integer)
                    {
                        if (jsonElement.ValueKind == JsonValueKind.Number && jsonElement.TryGetInt32(out int tempInt))
                            intVal = tempInt;
                    }
                    else if (additionProp.Type == PropertyType.Date)
                    {
                        if (jsonElement.ValueKind == JsonValueKind.String &&
                            DateTime.TryParse(jsonElement.GetString(), out DateTime tempDate))
                            dateVal = tempDate;
                    }
                }
                else
                {

                    if (additionProp.Type == PropertyType.String || additionProp.Type == PropertyType.Dropdown)
                    {
                        stringVal = rawValue?.ToString();
                    }
                    else if (additionProp.Type == PropertyType.Integer)
                    {
                        if (int.TryParse(rawValue?.ToString(), out int tempInt))
                            intVal = tempInt;
                    }
                    else if (additionProp.Type == PropertyType.Date)
                    {
                        if (DateTime.TryParse(rawValue?.ToString(), out DateTime tempDate))
                            dateVal = tempDate;
                    }
                }

                var employeeProperty = new EmployeeProperty()
                {
                    EmployeeID = newEmp.EmployeeCode,
                    PropertyID = additionProp.Id,
                    StringValue = additionProp.Type == PropertyType.String ? stringVal : null,
                    IntgerValue = additionProp.Type == PropertyType.Integer ? intVal : null,
                    DateValue = additionProp.Type == PropertyType.Date ? dateVal : null,
                    DropdownValues = additionProp.Type == PropertyType.Dropdown ? stringVal : null
                };

                newEmp.EmployeeProperties.Add(employeeProperty);
            }


            var requiredProps = await _propertiesRepo.RequierdProperties();
            foreach (var requiredProp in requiredProps)
            {
                if (!empFromRequest.EmployeePropertiesValues.ContainsKey(requiredProp.Name))
                    throw new InvalidOperationException($"Required property '{requiredProp.Name}' is missing");
            }

            await _empRepo.AddEmployeeAsync(newEmp);
            return newEmp;

        }

        public async Task<List<AdditionalProperties>> GetAllAdditionalPropertiesAsync()
        {
            return await _propertiesRepo.GetAdditionalPropertiesAsync();
        }

        public async Task<List<GetAllEmployeesDTO>> GetAllEmployyesAsync()
        {
            var employeesFromDB = await _empRepo.GetAllEmployeesAsync();

            if (employeesFromDB == null)
                return new List<GetAllEmployeesDTO>();

            var employeesDTO = new List<GetAllEmployeesDTO>();

            foreach (var empFromDB in employeesFromDB)
            {
                var employeeDTO = new GetAllEmployeesDTO
                {
                    EmployeeCode = empFromDB.EmployeeCode,
                    EmployeeName = empFromDB.Name,
                    AdditionalProperties = new List<AdditionalProperties>(),
                    EmployeeProperties = new List<EmployeeProperty>()
                };

                if (empFromDB.EmployeeProperties != null)
                {
                    foreach (var empProp in empFromDB.EmployeeProperties)
                    {
                        if (empProp.Properties != null)
                        {
                            employeeDTO.AdditionalProperties.Add(new AdditionalProperties
                            {
                                Id = empProp.Properties.Id,
                                Name = empProp.Properties.Name,
                                Type = empProp.Properties.Type,
                                IsRequierd = empProp.Properties.IsRequierd,
                                DropdownListAsJson = empProp.Properties.DropdownListAsJson,
                            });
                        }

                        employeeDTO.EmployeeProperties.Add(new EmployeeProperty
                        {
                            EmployeeID = empProp.EmployeeID,
                            PropertyID = empProp.PropertyID,
                            StringValue = empProp.StringValue,
                            IntgerValue = empProp.IntgerValue,
                            DateValue = empProp.DateValue,
                            DropdownValues = empProp.DropdownValues
                        });
                    }
                }
                employeesDTO.Add(employeeDTO);
            }


            return employeesDTO;
        }
        public async Task<Employee> GetByIdAsync(string code)
        {
            var employee = await _empRepo.GetByIdAsync(code);
            if (employee == null)
                return null;
            return employee;
        }


    }
}
