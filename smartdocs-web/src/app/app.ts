import { Component, inject, OnInit, signal } from '@angular/core';
import { DocumentSummary, SearchResult, SmartDocsService } from './smartdocs.service';

@Component({
  selector: 'app-root',
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit {
  private readonly service = inject(SmartDocsService);

  selectedFile = signal<File | null>(null);
  documentId = signal<string | null>(null);
  documents = signal<DocumentSummary[]>([]);
  question = signal('');
  answer = signal('');
  results = signal<SearchResult[]>([]);
  message = signal('');
  busy = signal(false);

  ngOnInit(): void {
    this.loadDocuments();
  }

  loadDocuments(): void {
    this.service.getDocuments().subscribe({
      next: documents => this.documents.set(documents),
      error: () => this.message.set('Could not load documents.')
    });
  }

  selectDocument(document: DocumentSummary): void {
    this.documentId.set(document.id);
    this.message.set(`Selected: ${document.fileName}`);
  }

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
      next: response => {
        this.documentId.set(response.id);
        this.busy.set(false);
        this.message.set(response.isDuplicate
          ? 'This document already exists. Selected the existing one.'
          : 'Document uploaded and indexed.');
        this.loadDocuments();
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

    const documentId = this.documentId();
    if (!documentId) {
      this.message.set('Please upload or select a document first.');
      return;
    }

    this.busy.set(true);
    this.message.set('Thinking...');
    this.answer.set('');
    this.results.set([]);

    this.service.ask(documentId, question).subscribe({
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