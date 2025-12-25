using Application.Query;
using Domain.Repository;
using MediatR;

namespace Application.Handler.QueryHandler;

public class SearchBooksQueryHandler
    : IRequestHandler<SearchBooksQuery, List<BookDto>>
{
    private readonly IBookRepo _repo;

    public SearchBooksQueryHandler(IBookRepo repo)
    {
        _repo = repo;
    }

    public async Task<List<BookDto>> Handle(
        SearchBooksQuery request,
        CancellationToken ct)
    {
        var books = await _repo.SearchByTitleAsync(request.Title, ct);

        return books
            .Select(b => new BookDto(b.Id, b.Title))
            .ToList();
    }
}