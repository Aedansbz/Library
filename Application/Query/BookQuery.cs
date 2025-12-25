using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Query;

public record SearchBooksQuery(string Title): IRequest<List<BookDto>>;
public record BookDto(int Id, string Title);
