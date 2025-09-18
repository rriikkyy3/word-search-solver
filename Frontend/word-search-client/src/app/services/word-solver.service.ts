import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

// Interfaces para tipado fuerte (coinciden con los DTOs de C#)
export interface WordSearchRequest {
  words: string[];
  puzzle: string[];
}

export interface WordSearchResult {
  word: string;
  isFound: boolean;
}

export interface WordSearchResponse {
  results: WordSearchResult[];
}

@Injectable({
  providedIn: 'root',
})
export class WordSolverService {
  // IMPORTANTE: Asegúrate de que esta URL coincida con la de tu backend
  private apiUrl = 'http://localhost:5235/api/wordsearch/solve';

  constructor(private http: HttpClient) {}

  public solve(request: WordSearchRequest): Observable<WordSearchResponse> {
    return this.http.post<WordSearchResponse>(this.apiUrl, request);
  }
}
