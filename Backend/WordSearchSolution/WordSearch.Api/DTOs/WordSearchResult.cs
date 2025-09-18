namespace WordSearch.Api.DTOs
{
    public class WordSearchResult
    {
        public string Word { get; set; } = string.Empty;
        public bool IsFound { get; set; }
    }
}