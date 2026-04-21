namespace Library.Entities.DTO;

public record CategoryDto
{
    public int Id { get; set; }
    public string Name { get; init; }
    public ICollection<Book> Books { get; init; }
}