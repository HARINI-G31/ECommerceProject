import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-admin-customer-management',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './admin-customer-management.html',
  styleUrl: './admin-customer-management.css'
})
export class AdminCustomerManagement {}
