using Library.Entities.LogModels;
using Library.Services.Abstracts;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;

namespace Library.Presentation.ActionFilters;

public class LogFilterAttribute : ActionFilterAttribute
{
    private readonly ILoggerService _logger;
    public LogFilterAttribute(ILoggerService logger)
    {
        _logger = logger;
    }
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        _logger.Info(Log("OnActionExecuting", context.RouteData));
    }
    private string Log(string modelName, RouteData routeData)
    {
        var logDetail = new LogDetails()
        {
            ModelName = modelName,
            Controller = routeData.Values["controller"],
            Action = routeData.Values["action"],
            CreatedAt = DateTime.Now
        };
        if (routeData.Values.Count >= 3) // 
        {
            logDetail.Id = routeData.Values["Id"];
        }
        return logDetail.ToString();
    }
}