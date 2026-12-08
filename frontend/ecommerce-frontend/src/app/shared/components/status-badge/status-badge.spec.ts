import { TestBed } from '@angular/core/testing';
import { StatusBadge } from './status-badge';

describe('StatusBadge', () => {
  it('renders the active label and style', async () => {
    await TestBed.configureTestingModule({
      imports: [StatusBadge]
    }).compileComponents();

    const fixture = TestBed.createComponent(StatusBadge);
    fixture.componentRef.setInput('isActive', true);
    fixture.detectChanges();

    const badge = fixture.nativeElement.querySelector('.status-badge');
    expect(badge.textContent.trim()).toBe('Active');
    expect(badge.classList.contains('active')).toBe(true);
    expect(badge.classList.contains('inactive')).toBe(false);
  });

  it('renders the inactive label and style', async () => {
    await TestBed.configureTestingModule({
      imports: [StatusBadge]
    }).compileComponents();

    const fixture = TestBed.createComponent(StatusBadge);
    fixture.componentRef.setInput('isActive', false);
    fixture.detectChanges();

    const badge = fixture.nativeElement.querySelector('.status-badge');
    expect(badge.textContent.trim()).toBe('Inactive');
    expect(badge.classList.contains('inactive')).toBe(true);
    expect(badge.classList.contains('active')).toBe(false);
  });
});
