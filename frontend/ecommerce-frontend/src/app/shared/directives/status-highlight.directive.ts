import { Directive, input } from '@angular/core';

@Directive({
  selector: '[appStatusHighlight]',
  standalone: true,
  host: {
    '[style.background-color]': 'isActive() ? null : inactiveBackground'
  }
})
export class StatusHighlightDirective {
  isActive = input.required<boolean>({ alias: 'appStatusHighlight' });
  readonly inactiveBackground = '#fff8e1';
}
