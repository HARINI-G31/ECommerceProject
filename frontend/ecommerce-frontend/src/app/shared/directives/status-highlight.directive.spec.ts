import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { StatusHighlightDirective } from './status-highlight.directive';

@Component({
  standalone: true,
  imports: [StatusHighlightDirective],
  template: '<div [appStatusHighlight]="isActive"></div>'
})
class StatusHighlightHost {
  isActive = true;
}

describe('StatusHighlightDirective', () => {
  it('does not highlight active rows', async () => {
    await TestBed.configureTestingModule({
      imports: [StatusHighlightHost]
    }).compileComponents();

    const fixture = TestBed.createComponent(StatusHighlightHost);
    fixture.detectChanges();

    const row = fixture.nativeElement.querySelector('div') as HTMLDivElement;
    expect(row.style.backgroundColor).toBe('');
  });

  it('highlights inactive rows', async () => {
    await TestBed.configureTestingModule({
      imports: [StatusHighlightHost]
    }).compileComponents();

    const fixture = TestBed.createComponent(StatusHighlightHost);
    fixture.componentInstance.isActive = false;
    fixture.detectChanges();

    const row = fixture.nativeElement.querySelector('div') as HTMLDivElement;
    expect(row.style.backgroundColor).toBeTruthy();
  });
});
