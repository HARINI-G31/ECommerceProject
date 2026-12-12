import { AsyncPipe, CurrencyPipe } from '@angular/common';
import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';

import { CartService } from '../../services/cart.service';

@Component({
  selector: 'app-cart',
  standalone: true,
  imports: [AsyncPipe, CurrencyPipe, RouterLink],
  templateUrl: './cart.html',
  styleUrl: './cart.css'
})
export class Cart {
  readonly cartService = inject(CartService);

  increase(itemId: number, quantity: number): void {
    this.cartService.updateQuantity(itemId, quantity + 1).subscribe();
  }

  decrease(itemId: number, quantity: number): void {
    if (quantity > 1) {
      this.cartService.updateQuantity(itemId, quantity - 1).subscribe();
    }
  }

  remove(itemId: number): void {
    this.cartService.removeItem(itemId).subscribe();
  }

  reload(): void {
    this.cartService.load();
  }
}
