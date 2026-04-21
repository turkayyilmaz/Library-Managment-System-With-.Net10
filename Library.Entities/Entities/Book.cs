namespace Library.Entities;

public class Book : BaseEntity
{
    public string Title { get; set; }
    public string ISBN { get; set; }
    public int PageCount { get; set; }
    public int StockCount { get; set; }

    // Foreign Keys
    public int AuthorId { get; set; }
    public int CategoryId { get; set; }

    // Navigation Properties
    public Author Author { get; set; }
    public Category Category { get; set; }
    public ICollection<Loan> Loans {get; set;}
}