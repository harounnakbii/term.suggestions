import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
3;
//import { throwError } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class SuggestionService {
  constructor(private http: HttpClient) {}
  private apiUrl = `http://localhost:5155/suggestions`;

  CheckSuggestions(term: string, suggestions: string, numberOfChoices: number) {
    const headers = new HttpHeaders({
      'Content-Type': 'application/json',
    });

    const options = {
      headers,
      observe: 'response' as const, // Pour avoir accès à la réponse complète
      responseType: 'json' as const,
    };

    const choices = suggestions.split(',');

    return this.http.post(
      `${this.apiUrl}/${term}?numberOfChoices=${numberOfChoices}`,
      choices,
      options
    );
  }
}
