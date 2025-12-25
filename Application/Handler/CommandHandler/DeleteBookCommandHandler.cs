using Application.Commands;
using Domain.Repository;
using MediatR;

namespace Application.Handler.CommandHandler;

public class DeleteBookCommandHandler : IRequestHandler<DeleteBookCommand, bool>
{
    private readonly IBookRepo _repo;
    public DeleteBookCommandHandler(IBookRepo repo) => _repo = repo;

    public Task<bool> Handle(DeleteBookCommand request, CancellationToken ct)
        => _repo.DeleteAsync(request.Id, ct);
}
