namespace Domain.Entity;

public class Book
{
    public int Id { get; private set; }
    public string Title { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }

    private Book() { } // ORM / Hydration

    private Book(int id, string title, DateTime createdAt)
    {
        Id = id;
        Title = title;
        CreatedAt = createdAt;
    }

    public static Book FromPersistence(
        int id,
        string title,
        DateTime createdAt)
        => new Book(id, title, createdAt);

    public Book(string title)
    {
        SetTitle(title);
        CreatedAt = DateTime.UtcNow;
    }

    public void SetTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title is required");

        Title = title.Trim();
    }
}
