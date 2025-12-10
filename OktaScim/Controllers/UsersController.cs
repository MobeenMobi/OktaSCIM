using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using OktaScim.Models;
using OktaScim.Services;

namespace OktaScim.Controllers;

[ApiController]
[Route("scim/v2/[controller]")]
public class UsersController : ControllerBase
{
    private readonly UserStore _store;

    public UsersController(UserStore store)
    {
        _store = store;
    }

    // GET /scim/v2/Users
    [HttpGet]
    public IActionResult GetUsers()
    {
        var users = _store.GetAll();
        return Ok(new
        {
            Resources = users,
            TotalResults = users.Count(),
            ItemsPerPage = 100
        });
    }

    // GET /scim/v2/Users/{id}
    [HttpGet("{id}")]
    public IActionResult GetUser(string id)
    {
        var user = _store.Get(id);
        return user == null ? NotFound() : Ok(user);
    }

    // POST /scim/v2/Users
    [HttpPost]
    public IActionResult CreateUser([FromBody] ScimUser user)
    {
        _store.Add(user);
        return Created($"/scim/v2/Users/{user.Id}", user);
    }

    // PATCH /scim/v2/Users/{id}
    [HttpPatch("{id}")]
    public IActionResult PatchUser(string id, [FromBody] JsonPatchDocument<ScimUser> patchDoc)
    {
        var user = _store.Get(id);
        if (user == null) return NotFound();

        patchDoc.ApplyTo(user);
        _store.Update(user);

        return Ok(user);
    }

    // DELETE /scim/v2/Users/{id}
    [HttpDelete("{id}")]
    public IActionResult DeleteUser(string id)
    {
        _store.Deactivate(id);
        return NoContent();
    }
}
