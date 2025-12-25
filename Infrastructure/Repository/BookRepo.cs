using Domain.Entity;
using Domain.Repository;
using Infrastructure.Persistence.DbFirst;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repository;

public class BookRepo : IBookRepo
{
    private readonly LibraryDbContext _db;

    public BookRepo(LibraryDbContext db)
    {
        _db = db;
    }

    public async Task<int> AddAsync(Book book, CancellationToken ct)
    {
        var entity = new BookEntity
        {
            Title = book.Title,
            CreatedAt = book.CreatedAt
        };

        _db.Books.Add(entity);
        await _db.SaveChangesAsync(ct);
        return entity.Id;
    }

    public async Task<bool> UpdateTitleAsync(int id, string title, CancellationToken ct)
    {
        var entity = await _db.Books.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity == null) return false;

        entity.Title = title;
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct)
    {
        var entity = await _db.Books.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity == null) return false;

        _db.Books.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<List<Book>> SearchByTitleAsync(
        string title,
        CancellationToken ct)
    {
        var entities = await _db.Books
            .AsNoTracking()
            .Where(x => x.Title.Contains(title))
            .ToListAsync(ct);

        return entities
            .Select(e => Book.FromPersistence(
                e.Id,
                e.Title,
                e.CreatedAt))
            .ToList();
    }
}
