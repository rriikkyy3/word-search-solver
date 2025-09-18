using System.Collections.Generic;

namespace WordSearch.Api.DTOs
{
    public class WordSearchResponse
    {
        public List<WordSearchResult> Results { get; set; } = new List<WordSearchResult>();
    }
}