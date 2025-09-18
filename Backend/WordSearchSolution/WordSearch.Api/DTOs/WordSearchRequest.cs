using System.Collections.Generic;

namespace WordSearch.Api.DTOs
{
    public class WordSearchRequest
    {
        public List<string> Words { get; set; } = new List<string>();
        public List<string> Puzzle { get; set; } = new List<string>();
    }
}