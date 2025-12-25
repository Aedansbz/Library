using Application.Commands;
using Domain.Entity;
using Domain.Repository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Handler.CommandHandler;

public class AddBookCommandHandler : IRequestHandler<AddBookCommand, int>
{
    private readonly IBookRepo _repo;

    public AddBookCommandHandler(IBookRepo repo) => _repo = repo;

    public async Task<int> Handle(AddBookCommand request, CancellationToken ct)
    {
        var book = new Book(request.Title);
        return await _repo.AddAsync(book, ct);
    }
}
