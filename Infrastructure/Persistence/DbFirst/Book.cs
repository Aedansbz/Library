using System;
using System.Collections.Generic;

namespace Infrastructure.Persistence.DbFirst;

public partial class BookEntity
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public DateTime CreatedAt { get; set; }
}
