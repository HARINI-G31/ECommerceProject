
export interface ProductResponse {
  productId: number;
  productCode: string;
  categoryId: number;
  categoryName: string;
  productName: string;
  sku: string;
  description: string;
  price: number;
  isActive: boolean;
  createdAt: string;
  updatedAt: string | null;
}

export interface CreateProductRequest {
  productCode: string;
  categoryId: number;
  productName: string;
  sku: string;
  description: string;
  price: number;
  isActive: boolean;
}

export interface UpdateProductRequest {
  productCode: string;
  categoryId: number;
  productName: string;
  sku: string;
  description: string;
  price: number;
  isActive: boolean;
}
