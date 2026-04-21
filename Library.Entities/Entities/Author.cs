namespace Library.Entities;

public class Author : BaseEntity
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Biography { get; set; }

    // Bir yazarın birden fazla kitabı olabilir
    public ICollection<Book> Books { get; set; }
}

