import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

export interface SearchResult {
  chunkIndex: number;
  score: number;
  preview: string;
}

export interface SearchResponse {
  question: string;
  answer: string;
  results: SearchResult[];
}

export interface UploadResponse {
  id: string;
  fileName: string;
  chunkCount: number;
  message: string;
  isDuplicate?: boolean;
}

export interface DocumentSummary {
  id: string;
  fileName: string;
  fileSize: number;
  uploadedAt: string;
}

@Injectable({ providedIn: 'root' })
export class SmartDocsService {
  private readonly http = inject(HttpClient);
  // private readonly baseUrl = 'http://localhost:5000/api';
  private readonly baseUrl = 'https://smartdocs-api-ahmad-edbghmb7b5d4c8b9.centralindia-01.azurewebsites.net/api';

  getDocuments(): Observable<DocumentSummary[]> {
    return this.http.get<DocumentSummary[]>(`${this.baseUrl}/documents`);
  }

  upload(file: File): Observable<UploadResponse> {
    const formData = new FormData();
    formData.append('file', file);
    return this.http.post<UploadResponse>(`${this.baseUrl}/documents/upload`, formData);
  }

  ask(documentId: string, question: string): Observable<SearchResponse> {
    return this.http.post<SearchResponse>(`${this.baseUrl}/search`, { documentId, question });
  }
}