import { Component, OnInit } from '@angular/core';
import { SuggestionService } from '../../services/suggestions.service';
import { FormBuilder, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { HttpResponse } from '@angular/common/http';

type SuggestionFormInput = {
  term: string;
  suggestions: string;
  numberOfChoices: number;
};

@Component({
  selector: 'app-suggestions-form',
  templateUrl: './suggestions.form.component.html',
  standalone: true,
  styleUrl: './suggestions.form.component.css',
  imports: [ReactiveFormsModule, CommonModule],
})
export class SuggestionsFormComponent implements OnInit {
  constructor(private suggestionsService: SuggestionService, private fb: FormBuilder) {}

  ngOnInit(): void {
    this.createForm();
  }

  private createForm(): void {
    this.suggestionForm = this.fb.group({
      term: [''],
      suggestions: [''],
      numberOfChoices: [1],
    });
  }

  results: string[] = [];

  suggestionForm!: FormGroup;

  onSubmit(): void {
    const formValue: SuggestionFormInput = this.suggestionForm.value;
    this.suggestionsService
      .CheckSuggestions(formValue.term, formValue.suggestions, formValue.numberOfChoices)
      .subscribe((response: any) => {
        console.log(response);
        this.results = response.body;
      });
  }
}
