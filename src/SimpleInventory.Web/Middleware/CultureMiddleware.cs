using System.Globalization;

namespace SimpleInventory.Web.Middleware;

public class CultureMiddleware
{
    private readonly RequestDelegate next;

    public CultureMiddleware(RequestDelegate next)
    {
        this.next = next;
    }
    public async Task Invoke(HttpContext context)
    {
        var culture = new CultureInfo("pt-BR");
        CultureInfo.CurrentCulture = culture;
        CultureInfo.CurrentUICulture = culture;
        await next(context);
    }
}
