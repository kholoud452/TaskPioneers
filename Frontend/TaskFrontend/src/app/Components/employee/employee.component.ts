import { Component, OnInit } from '@angular/core';
import { EmployeeServiceService } from '../../Services/employee-service.service';
import { IEmployeeDto } from '../../Models/IEmployeeDto';
import { IAddEmployeeDto } from '../../Models/IAddEmployeeDto';

@Component({
  selector: 'app-employee',
  standalone: false,
  templateUrl: './employee.component.html',
  styleUrl: './employee.component.css'
})
export class EmployeeComponent implements OnInit {

allEmployees:IEmployeeDto[]=[];
getEmployeeById: IEmployeeDto | undefined;



constructor(private _EmployeeServiceService:EmployeeServiceService) {}

GetAllEmployees() {
  this._EmployeeServiceService.getEmployees().subscribe({
    next: (response) => {
      this.allEmployees = response;
      console.log('Employees fetched successfully:', this.allEmployees);
    },
    error: (error) => {
      console.error('Error fetching employees:', error);
    }
  });
}

GetEmployeeById(id: string) {
  this._EmployeeServiceService.GetEmployeeById(id).subscribe({
    next: (response) => {
      this.getEmployeeById = response;
      console.log('Employee fetched successfully:', this.getEmployeeById);
    },
    error: (error) => {
      console.error('Error fetching employee by ID:', error);
    }
  });
}



getTypeName(type: number): string {
  switch(type) {
    case 0: return 'String';
    case 1: return 'Number';
    case 2: return 'Date';
    case 3: return 'Dropdown';
    default: return 'Unknown';
  }
}

parseDropdownOptions(json: string): string[] {
  if (!json) return [];
  try {
    const options = JSON.parse(json);
    return Array.isArray(options) ? options : [];
  } catch {
    return [];
  }
}

getPropertyName(propertyId: number): string {
  const prop = this.allEmployees
    .flatMap(e => e.additionalProperties)
    .find(p => p.id === propertyId);
  return prop?.name || `Property ${propertyId}`;
}

displayPropertyValue(prop: any): string {
  if (!prop) return 'N/A';

  if (prop.stringValue !== undefined && prop.stringValue !== null) {
    return prop.stringValue.toString();
  }
  
  if (prop.intgerValue !== undefined && prop.intgerValue !== null) {
    return prop.intgerValue.toString();
  }
  
  if (prop.dateValue) {
    try {
      return new Date(prop.dateValue).toLocaleDateString();
    } catch {
      return 'Invalid Date';
    }
  }
  
  if (prop.dropdownValues !== undefined && prop.dropdownValues !== null) {
    return Array.isArray(prop.dropdownValues) 
      ? prop.dropdownValues.join(', ') 
      : prop.dropdownValues.toString();
  }
  
  return '';
}

ngOnInit(): void {
  this.GetAllEmployees();
}
}
