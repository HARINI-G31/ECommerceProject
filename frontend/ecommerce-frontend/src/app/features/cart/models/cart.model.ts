export interface CartItem {
  cartItemId: number;
  productId: number;
  productName: string;
  productCode: string;
  sku: string;
  unitPrice: number;
  quantity: number;
  itemSubtotal: number;
  availableStock: number;
}

export interface CartResponse {
  cartId: number;
  items: CartItem[];
  totalItemCount: number;
  cartSubtotal: number;
  cartTotal: number;
}

export interface AddCartItemRequest {
  productId: number;
  quantity: number;
}

export interface UpdateCartItemRequest {
  quantity: number;
}
