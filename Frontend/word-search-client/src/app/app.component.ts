import { Component } from '@angular/core';
import { WordSolverService, WordSearchResult } from './services/word-solver.service';

import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent {

  public results: WordSearchResult[] | null = null;
  public isLoading = false;
  title = 'word-search-client';

  constructor(private wordSolverService: WordSolverService) {}

  public solveSearch(rawWords: string, rawPuzzle: string): void {
    if (!rawWords.trim() || !rawPuzzle.trim()) {
      alert('Por favor, ingresa tanto las palabras como la sopa de letras.');
      return;
    }

    const words = rawWords.trim().split(/[\r\n]/g).filter(w => w);
    const puzzle = rawPuzzle.trim().split(/[\r\n]/g).filter(row => row);

    this.isLoading = true;
    this.results = null;

    this.wordSolverService.solve({ words, puzzle }).subscribe({
      next: (response) => {
        this.results = response.results;
        this.isLoading = false;
      },
      error: (err) => {
        console.error('Ocurrió un error al llamar a la API', err);
        alert('No se pudo conectar con el servidor. Revisa la consola para más detalles.');
        this.isLoading = false;
      }
    });
  }
}
