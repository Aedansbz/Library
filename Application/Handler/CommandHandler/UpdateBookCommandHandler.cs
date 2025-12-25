using Application.Commands;
using Domain.Repository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Handler.CommandHandler;

public class UpdateBookTitleCommandHandler : IRequestHandler<UpdateBookTitleCommand, bool>
{
    private readonly IBookRepo _repo;
    public UpdateBookTitleCommandHandler(IBookRepo repo) => _repo = repo;

    public async Task<bool> Handle(UpdateBookTitleCommand request, CancellationToken ct)
        => await _repo.UpdateTitleAsync(request.Id, request.Title, ct);
}