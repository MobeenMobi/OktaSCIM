using Microsoft.AspNetCore.Mvc;

namespace OktaScim.Controllers;

[ApiController]
[Route("scim/v2/[controller]")]
public class ServiceProviderConfigController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            schemas = new[] { "urn:ietf:params:scim:schemas:core:2.0:ServiceProviderConfig" },
            patch = new { supported = true },
            filter = new { supported = true },
            sort = new { supported = false },
            etag = new { supported = false },
            changePassword = new { supported = false },
        });
    }
}
