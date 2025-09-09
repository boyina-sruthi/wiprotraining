import { Component } from '@angular/core';
import { FileOperations } from './file-operations/file-operations';


@Component({
  selector: 'app-root',
  standalone: true,
  imports: [FileOperations],
  template: `
    <app-file-operations></app-file-operations>
  `,
  styles: []
})
export class AppComponent {}