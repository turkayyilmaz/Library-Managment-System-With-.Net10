using Library.Services.Abstracts;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
namespace Library.Services.Concretes;

public class CurrentService : ICurrentService
{
    // servis katmanı classlib olduğundan IHttpContextAccessor burada tanımlı değil
    // ayrı olarak indirelim
    // dotnet add package Microsoft.AspNetCore.Http.Abstractions
    private readonly IHttpContextAccessor _httpContextAccessor;
    public CurrentService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }
    // UserId ve UserName gibi bilgileri, JWT'den veya kimlik doğrulama mekanizmasından çekmek için kullanacağız
    public string UserId => _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
    public string UserName => _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Name) ?? string.Empty;

}