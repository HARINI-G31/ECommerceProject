import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'statusLabel',
  standalone: true
})
export class StatusLabelPipe implements PipeTransform {
  transform(isActive: boolean): string {
    return isActive ? 'Active' : 'Inactive';
  }
}
