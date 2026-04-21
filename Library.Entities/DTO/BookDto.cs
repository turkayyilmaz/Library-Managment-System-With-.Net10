namespace Library.Entities.DTO;

// bu sınıf BookManipulation'dan miras almamalı. BookManipulation sadece update ve create için.
public record BookDto
{
    public int Id {get; init;}
    public string Title { get; init; }
    public string ISBN { get; init; }
    public int PageCount { get; init; }
    public int StockCount { get; init; }
    public int AuthorId { get; init; }
    public int CategoryId { get; init; }
}