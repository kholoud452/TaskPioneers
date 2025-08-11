export interface IEmployeeDto {
    employeeCode: string
    employeeName: string
    additionalProperties: AdditionalProperty[]
    employeeProperties: EmployeeProperty[]
  }
  
  export interface AdditionalProperty {
    id: number
    name: string
    type: number
    isRequierd: boolean
    dropdownListAsJson: string
  }
  
  export interface EmployeeProperty {
    employeeID: string
    propertyID: number
    stringValue?: string
    intgerValue: any
    dateValue?: string
    dropdownValues: any
  }