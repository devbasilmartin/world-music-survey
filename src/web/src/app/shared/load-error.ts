import { Component, input, output } from '@angular/core';

@Component({
  selector: 'app-load-error',
  template: `
    <div class="notice error" role="alert">
      <p>{{ message() }}</p>
      <button type="button" (click)="retry.emit()">Try again</button>
    </div>
  `,
})
export class LoadError {
  readonly message = input('Could not reach the survey API.');
  readonly retry = output();
}
