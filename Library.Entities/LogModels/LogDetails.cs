using System.Text.Json;

namespace Library.Entities.LogModels;

public class LogDetails
{
    public Object? ModelName { get; set; }
    public Object? Controller { get; set; }
    public Object? Action { get; set; }
    public Object? Id { get; set; }
    public Object? CreatedAt { get; set; }
    public LogDetails()
    {
        CreatedAt = DateTime.Now;
    }
    public override string ToString()
    {
        return JsonSerializer.Serialize(this, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });
    }
}