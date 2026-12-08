
export interface CategoryResponse {
  categoryId: number;
  categoryName: string;
  description: string;
  isActive: boolean;
  createdAt: string;
}

export interface CreateCategoryRequest {
  categoryName: string;
  description: string;
}

export interface UpdateCategoryRequest {
  categoryName: string;
  description: string;
  isActive: boolean;
}
