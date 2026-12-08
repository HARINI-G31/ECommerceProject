
import { Component, OnInit, signal } from '@angular/core';
import { CurrencyPipe } from '@angular/common';

import { ProductService } from '../../services/product.service';
import { ProductResponse } from '../../models/product.model';
import { StatusBadge } from '../../../../shared/components/status-badge/status-badge';
import { StatusHighlightDirective } from '../../../../shared/directives/status-highlight.directive';

@Component({
  selector: 'app-product-list',
  standalone: true,
  imports: [CurrencyPipe, StatusBadge, StatusHighlightDirective],
  templateUrl: './product-list.html',
  styleUrl: './product-list.css'
})
export class ProductList implements OnInit {

  products = signal<ProductResponse[]>([]);
  isLoading = signal(false);
  errorMessage = signal('');

  constructor(private productService: ProductService) {}

  ngOnInit(): void {
    this.loadProducts();
  }

  loadProducts(): void {
    this.isLoading.set(true);
    this.errorMessage.set('');

    this.productService.getAll().subscribe({
      next: (data) => {
        this.products.set(data);
        this.isLoading.set(false);
      },
      error: (error) => {
        console.error('Product API error:', error);

        this.errorMessage.set(
          'Unable to load products. Please try again.'
        );

        this.isLoading.set(false);
      }
    });
  }
}
