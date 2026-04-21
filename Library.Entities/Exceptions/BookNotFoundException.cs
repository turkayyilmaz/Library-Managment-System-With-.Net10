namespace Library.Entities.Exceptions;

public sealed class BookNotFoundException : NotFoundException
{
    public BookNotFoundException(int id) : base($"There is no any Book with {id}. id number")
    {
    }
}