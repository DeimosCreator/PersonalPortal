using Microsoft.AspNetCore.Mvc;

namespace PersonalPortal.Controllers;

public abstract class BaseController : ControllerBase
{
    protected string GetProfileKey()
    {
        var headerValue = Request.Headers["X-Profile-Id"].FirstOrDefault();
        return string.IsNullOrWhiteSpace(headerValue) ? "default" : headerValue.Trim();
    }
}