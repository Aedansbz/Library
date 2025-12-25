using Domain.Entity;

namespace Domain.Repository;

public interface IBookRepo
{
    Task<int> AddAsync(Book book, CancellationToken ct);
    Task<bool> UpdateTitleAsync(int id, string title, CancellationToken ct);
    Task<bool> DeleteAsync(int id, CancellationToken ct);
    Task<List<Book>> SearchByTitleAsync(string title, CancellationToken ct);
}
