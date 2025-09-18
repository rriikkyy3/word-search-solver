import { TestBed } from '@angular/core/testing';

import { WordSolverService } from './word-solver.service';

describe('WordSolverService', () => {
  let service: WordSolverService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(WordSolverService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
