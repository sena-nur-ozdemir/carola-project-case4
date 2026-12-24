using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.AspNetCore.Mvc.Authorization;

namespace Carola.WebUI.Security;

public sealed class AdminAuthorizationConvention : IApplicationModelConvention
{
    public void Apply(ApplicationModel application)
    {
        foreach (var controller in application.Controllers)
            if (controller.RouteValues.TryGetValue("area", out var area) &&
                string.Equals(area, "Admin", StringComparison.OrdinalIgnoreCase))
                controller.Filters.Add(new AuthorizeFilter("AdminOnly"));
    }
}
