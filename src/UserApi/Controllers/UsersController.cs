using Microsoft.AspNetCore.Mvc;
using UserApi.Models;

namespace UserApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private static readonly List<User> Users = new()
    {
        new User { Id = "usr-001", Username = "jdoe", Email = "jdoe@example.com", FullName = "John Doe", Role = "Admin" },
        new User { Id = "usr-002", Username = "asmith", Email = "asmith@example.com", FullName = "Alice Smith", Role = "User" }
    };

    [HttpGet]
    public ActionResult<IEnumerable<User>> GetAll() => Ok(Users);

    [HttpGet("{id}")]
    public ActionResult<User> GetById(string id)
    {
        var user = Users.FirstOrDefault(u => u.Id == id);
        return user is null ? NotFound() : Ok(user);
    }

    [HttpPost]
    public ActionResult<User> Create([FromBody] CreateUserRequest request)
    {
        var user = new User
        {
            Username = request.Username,
            Email = request.Email,
            FullName = request.FullName,
            Role = request.Role
        };
        Users.Add(user);
        return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
    }

    [HttpPut("{id}")]
    public ActionResult<User> Update(string id, [FromBody] CreateUserRequest request)
    {
        var user = Users.FirstOrDefault(u => u.Id == id);
        if (user is null) return NotFound();
        user.Username = request.Username;
        user.Email = request.Email;
        user.FullName = request.FullName;
        user.Role = request.Role;
        return Ok(user);
    }
}
