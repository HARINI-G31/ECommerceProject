
import { Routes } from '@angular/router';
import { CategoryList } from './features/categories/components/category-list/category-list';
import { ProductList } from './features/products/components/product-list/product-list';


export const routes: Routes = [
  {
    path: 'categories',
    component: CategoryList
  },
  {
    path: 'products',
    component: ProductList
  },
  {
    path: '',
    redirectTo: 'categories',
    pathMatch: 'full'
  }
  
];
