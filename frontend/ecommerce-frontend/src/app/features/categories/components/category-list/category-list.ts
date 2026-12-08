
import { Component, OnInit, signal } from '@angular/core';
import { CategoryService } from '../../services/category.service';
import { CategoryResponse } from '../../models/category.model';
import { StatusBadge } from '../../../../shared/components/status-badge/status-badge';
import { StatusHighlightDirective } from '../../../../shared/directives/status-highlight.directive';

@Component({
  selector: 'app-category-list',
  standalone: true,
  imports: [StatusBadge, StatusHighlightDirective],
  templateUrl: './category-list.html',
  styleUrl: './category-list.css'
})
export class CategoryList implements OnInit {

  categories = signal<CategoryResponse[]>([]);
  isLoading = signal(false);
  errorMessage = signal('');

  constructor(private categoryService: CategoryService) {}

  ngOnInit(): void {
    this.loadCategories();
  }

  loadCategories(): void {
    this.isLoading.set(true);
    this.errorMessage.set('');

    this.categoryService.getAll().subscribe({
      next: (data) => {
        this.categories.set(data);
        this.isLoading.set(false);
      },
      error: (error) => {
        console.error('Category API error:', error);
        this.errorMessage.set(
          'Unable to load categories. Please try again.'
        );
        this.isLoading.set(false);
      }
    });
  }
}
