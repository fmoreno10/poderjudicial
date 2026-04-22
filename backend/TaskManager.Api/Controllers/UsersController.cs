using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Data;
using TaskManager.Api.DTOs.Output;

namespace TaskManager.Api.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController(AppDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserOutputDto>>> GetUsers()
    {
        var users = await dbContext.Users.AsNoTracking()
            .OrderBy(u => u.Nombre)
            .Select(u => new UserOutputDto(u.Id, u.Nombre, u.Email, u.FechaCreacion))
            .ToListAsync();

        return Ok(users);
    }
}
