namespace Library.Services.Abstracts;

public interface ICurrentService
{
    string UserId { get; }
    string UserName { get; }
}