import { Injectable } from '@angular/core';
import { enviroment } from '../../environment/environment';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { AdditionalProperty, IEmployeeDto } from '../Models/IEmployeeDto';
import { IAddEmployeeDto } from '../Models/IAddEmployeeDto';

@Injectable({
  providedIn: 'root'
})
export class EmployeeServiceService {
private baseUrl = enviroment.apiUrl;

  constructor(private _HttpClient:HttpClient) { }

  getEmployees():Observable<IEmployeeDto[]> {
    return this._HttpClient.get<IEmployeeDto[]>(`${this.baseUrl}/Employee`);
  }

  AddEmployee(employee:IAddEmployeeDto):Observable<IAddEmployeeDto> {
    return this._HttpClient.post<IAddEmployeeDto>(`${this.baseUrl}/Employee`, employee);
  }

  GetEmployeeById(id: string): Observable<IEmployeeDto> {
    return this._HttpClient.get<IEmployeeDto>(`${this.baseUrl}/Employee/${id}`);
  }

  GetAdditionalProperties(): Observable<AdditionalProperty[]> {
    return this._HttpClient.get<AdditionalProperty[]>(`${this.baseUrl}/AdditionalProperties`);
  }
}
