using System.Collections.Generic;
using WordSearch.Api.DTOs;

namespace WordSearch.Api.Services
{
    public class WordSearchService : IWordSearchService
    {
        private readonly (int dr, int dc)[] _directions = new[]
        {
            (0, 1),   // Derecha
            (0, -1),  // Izquierda
            (1, 0),   // Abajo
            (-1, 0),  // Arriba
            (1, 1),   // Diagonal Abajo-Derecha
            (1, -1),  // Diagonal Abajo-Izquierda
            (-1, 1),  // Diagonal Arriba-Derecha
            (-1, -1)  // Diagonal Arriba-Izquierda
        };

        public WordSearchResponse Solve(WordSearchRequest request)
        {
            var response = new WordSearchResponse
            {
                Results = new List<WordSearchResult>()
            };

            foreach (var word in request.Words)
            {
                bool isFound = SearchWordInGrid(word.ToUpper(), request.Puzzle);
                response.Results.Add(new WordSearchResult { Word = word, IsFound = isFound });
            }

            return response;
        }

        private bool SearchWordInGrid(string word, List<string> grid)
        {
            if (string.IsNullOrEmpty(word) || grid.Count == 0) return false;
            int numRows = grid.Count;
            int numCols = grid[0].Length;

            for (int r = 0; r < numRows; r++)
            {
                for (int c = 0; c < numCols; c++)
                {
                    if (grid[r][c] == word[0])
                    {
                        foreach (var dir in _directions)
                        {
                            if (CheckDirection(word, grid, r, c, dir.dr, dir.dc))
                            {
                                return true;
                            }
                        }
                    }
                }
            }

            return false;
        }

        private bool CheckDirection(string word, List<string> grid, int startRow, int startCol, int dr, int dc)
        {
            int numRows = grid.Count;
            int numCols = grid[0].Length;

            for (int i = 0; i < word.Length; i++)
            {
                int currentRow = startRow + i * dr;
                int currentCol = startCol + i * dc;

                if (currentRow < 0 || currentRow >= numRows || currentCol < 0 || currentCol >= numCols)
                {
                    return false;
                }

                if (grid[currentRow][currentCol] != word[i])
                {
                    return false;
                }
            }

            return true;
        }
    }
}