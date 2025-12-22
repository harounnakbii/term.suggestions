import { SuggestionsFormComponent } from '../components/suggestions.form/suggestions.form.component';
import { Component, signal } from '@angular/core';

@Component({
  selector: 'app-root',
  templateUrl: './app.html',
  standalone: false,
  styleUrl: './app.css',
})
export class App {
  protected readonly title = signal('term.suggestion.client');
}
