export interface IAddEmployeeDto {
    employeeCode: string
    employeeName: string
    additionalProperties: AddAdditionalProperty[]
    employeePropertiesValues: EmployeePropertiesValues
  }
  
  export interface AddAdditionalProperty {
    name: string
    type: number
    isRequierd: boolean
    dropdownOptions: string[]
  }
  
  export interface EmployeePropertiesValues {
    additionalProp1: string
    additionalProp2: string
    additionalProp3: string
  }