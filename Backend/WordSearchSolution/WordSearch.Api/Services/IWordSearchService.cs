using WordSearch.Api.DTOs;

namespace WordSearch.Api.Services
{
    public interface IWordSearchService
    {
        WordSearchResponse Solve(WordSearchRequest request);
    }
}