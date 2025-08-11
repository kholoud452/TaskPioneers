import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { EmployeeComponent } from './Components/employee/employee.component';
import { AddemployeeComponent } from './Components/addemployee/addemployee.component';

const routes: Routes = [
  {path: '', redirectTo: '/employee', pathMatch: 'full'},
  {path: 'employee', component: EmployeeComponent},
  {path: 'addemployee', component: AddemployeeComponent}
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
