import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Observable, Subject, of, throwError } from 'rxjs';
import { CategoryResponse } from '../../models/category.model';
import { CategoryService } from '../../services/category.service';
import { CategoryList } from './category-list';

describe('CategoryList', () => {
  let component: CategoryList;
  let fixture: ComponentFixture<CategoryList>;

  const categoryServiceMock = {
    getAll: vi.fn<() => Observable<CategoryResponse[]>>()
  };

  beforeEach(async () => {
    categoryServiceMock.getAll.mockReset().mockReturnValue(of([]));

    await TestBed.configureTestingModule({
      imports: [CategoryList],
      providers: [{ provide: CategoryService, useValue: categoryServiceMock }]
    }).compileComponents();

    fixture = TestBed.createComponent(CategoryList);
    component = fixture.componentInstance;
  });

  afterEach(() => {
    vi.restoreAllMocks();
  });

  it('creates the component', () => {
    fixture.detectChanges();

    expect(component).toBeTruthy();
  });

  it('shows a loading state until the categories arrive', () => {
    const response = new Subject<CategoryResponse[]>();
    categoryServiceMock.getAll.mockReturnValue(response.asObservable());

    fixture.detectChanges();
    expect(component.isLoading()).toBe(true);
    expect(fixture.nativeElement.textContent).toContain('Loading categories...');

    response.next([]);
    fixture.detectChanges();

    expect(component.isLoading()).toBe(false);
  });

  it('renders category information and active/inactive badges', () => {
    const categories: CategoryResponse[] = [
      {
        categoryId: 1,
        categoryName: 'Books',
        description: 'Printed books',
        isActive: true,
        createdAt: '2026-01-01T00:00:00Z'
      },
      {
        categoryId: 2,
        categoryName: 'Games',
        description: 'Board games',
        isActive: false,
        createdAt: '2026-01-02T00:00:00Z'
      }
    ];
    categoryServiceMock.getAll.mockReturnValue(of(categories));

    fixture.detectChanges();

    const element = fixture.nativeElement as HTMLElement;
    const rows = element.querySelectorAll('tbody tr');
    expect(rows).toHaveLength(2);
    expect(rows[0].textContent).toContain('Books');
    expect(rows[0].textContent).toContain('Printed books');
    expect(rows[0].querySelector('.status-badge')?.textContent?.trim()).toBe('Active');
    expect(rows[1].textContent).toContain('Games');
    expect(rows[1].querySelector('.status-badge')?.textContent?.trim()).toBe('Inactive');
  });

  it('shows an error message when loading categories fails', () => {
    vi.spyOn(console, 'error').mockImplementation(() => {});
    categoryServiceMock.getAll.mockReturnValue(
      throwError(() => new Error('Request failed'))
    );

    fixture.detectChanges();

    expect(component.errorMessage()).toContain('Unable to load categories');
    expect(fixture.nativeElement.textContent).toContain(
      'Unable to load categories. Please try again.'
    );
    expect(fixture.nativeElement.querySelector('button')?.textContent).toContain('Retry');
  });

  it('shows an empty state when no categories are returned', () => {
    fixture.detectChanges();

    expect(fixture.nativeElement.textContent).toContain('No categories found.');
    expect(fixture.nativeElement.querySelector('table')).toBeNull();
  });
});
