namespace Library.Entities;

public record AuthorDto
{
    public int Id { get; init; }
    public string FirstName { get; init; }
    public string LastName { get; init; }
    public string Biography { get; init; }

    // Bir yazarın birden fazla kitabı olabilir
    public ICollection<Book> Books { get; init; }
}
