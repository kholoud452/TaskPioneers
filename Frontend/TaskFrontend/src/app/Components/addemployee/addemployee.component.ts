import { Component, OnInit } from '@angular/core';
import { EmployeeServiceService } from '../../Services/employee-service.service';
import { IAddEmployeeDto } from '../../Models/IAddEmployeeDto';
import { FormBuilder, FormGroup, FormArray, Validators, FormControl, AbstractControl } from '@angular/forms';
import { AdditionalProperty } from '../../Models/IEmployeeDto';
import { Router } from '@angular/router';

@Component({
  selector: 'app-addemployee',
  standalone: false,
  templateUrl: './addemployee.component.html',
  styleUrl: './addemployee.component.css'
})
export class AddemployeeComponent implements OnInit {

  employeeForm!: FormGroup;

  get additionalProperties(): FormArray {
    return this.employeeForm.get('additionalProperties') as FormArray;
  }

  get employeePropertiesValues(): FormGroup {
    return this.employeeForm.get('employeePropertiesValues') as FormGroup;
  }

  constructor(
    private fb: FormBuilder,
    private employeeService: EmployeeServiceService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.employeeForm = this.fb.group({
      employeeCode: ['', Validators.required],
      employeeName: ['', Validators.required],
      additionalProperties: this.fb.array([]),
      employeePropertiesValues: this.fb.group({})
    });

    this.GetAdditionalProperties();
  }

  GetAdditionalProperties() {
    this.employeeService.GetAdditionalProperties().subscribe({
      next: (response) => {
        const empPropsValuesGroup: { [key: string]: FormControl } = {};

        response.forEach((prop: any) => {
          this.additionalProperties.push(this.createPropertyGroup({
            ...prop,
            isExisting: true
          }));
          empPropsValuesGroup[prop.name] = new FormControl('');
        });

        this.employeeForm.setControl('employeePropertiesValues', this.fb.group(empPropsValuesGroup));
      },
      error: (error) => {
        console.error('Error fetching:', error);
      }
    });
  }

  createPropertyGroup(prop?: any): FormGroup {
    return this.fb.group({
      name: [prop?.name || '', Validators.required],
      isRequired: [prop?.isRequierd || false],
      type: [prop?.type ?? 0, Validators.required],
      dropdownOptions: this.fb.array(prop?.dropdownOptions || []),
      isExisting: [prop?.isExisting || false]
    });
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

  addProperty() {
    this.additionalProperties.push(this.createPropertyGroup({
      isExisting: false
    }));
  }

  // تفعيل إضافة الـ control للـ values عند الانتهاء من كتابة الاسم
  onPropertyNameSet(index: number) {
    const name = this.additionalProperties.at(index).get('name')?.value;
    if (name && !this.employeePropertiesValues.contains(name)) {
      this.employeePropertiesValues.addControl(name, new FormControl(''));
    }
  }

  onSubmit() {
    if (this.employeeForm.invalid) {
      this.employeeForm.markAllAsTouched();
      alert('Please fill all required fields.');
      return;
    }

    const formValue = this.employeeForm.value;

    const newAdditionalProps = formValue.additionalProperties
      .filter((prop: any) => !prop.isExisting)
      .map((prop: any) => ({
        name: prop.name,
        type: prop.type,
        isRequierd: prop.isRequired,
        dropdownOptions: prop.type === 3 ? prop.dropdownOptions : []
      }));

    const employeePropsValues = formValue.employeePropertiesValues;

    const newEmployee: IAddEmployeeDto = {
      employeeCode: formValue.employeeCode,
      employeeName: formValue.employeeName,
      additionalProperties: newAdditionalProps,
      employeePropertiesValues: employeePropsValues
    };

    console.log('Payload:', newEmployee);

    this.employeeService.AddEmployee(newEmployee).subscribe({
      next: () => {
        alert('Employee added successfully');
        this.employeeForm.reset();
        this.router.navigate(['/employee']);
      },
      error: (err) => {
        alert('Error adding employee');
        console.error(err);
      }
    });
  }
}
