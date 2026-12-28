import { Component, inject, signal } from '@angular/core';
import { SearchResult, SmartDocsService } from './smartdocs.service';

@Component({
  selector: 'app-root',
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  private readonly service = inject(SmartDocsService);

  selectedFile = signal<File | null>(null);
  question = signal('');
  answer = signal('');
  results = signal<SearchResult[]>([]);
  message = signal('');
  busy = signal(false);

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.selectedFile.set(input.files?.[0] ?? null);
  }

  onQuestionInput(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.question.set(input.value);
  }

  upload(): void {
    const file = this.selectedFile();
    if (!file) {
      this.message.set('Please choose a PDF first.');
      return;
    }

    this.busy.set(true);
    this.message.set('Uploading and indexing...');

    this.service.upload(file).subscribe({
      next: () => {
        this.busy.set(false);
        this.message.set('Document uploaded and indexed.');
      },
      error: () => {
        this.busy.set(false);
        this.message.set('Upload failed. Check that the API is running.');
      }
    });
  }

  ask(): void {
    const question = this.question().trim();
    if (!question) {
      this.message.set('Please type a question first.');
      return;
    }

    this.busy.set(true);
    this.message.set('Thinking...');
    this.answer.set('');
    this.results.set([]);

    this.service.ask(question).subscribe({
      next: response => {
        this.busy.set(false);
        this.message.set('');
        this.answer.set(response.answer);
        this.results.set(response.results);
      },
      error: () => {
        this.busy.set(false);
        this.message.set('Could not get an answer. Check that the API is running.');
      }
    });
  }
}