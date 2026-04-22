using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Data;
using TaskManager.Api.DTOs.Input;
using TaskManager.Api.DTOs.Output;
using TaskManager.Api.Extensions;
using TaskManager.Api.Models;

namespace TaskManager.Api.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController(AppDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaskOutputDto>>> GetTasks([FromQuery] string? status)
    {
        var query = dbContext.Tasks.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
        {
            if (!TaskStatusExtensions.TryParseStatus(status, out var parsedStatus))
            {
                return BadRequest(new { error = "INVALID_STATUS", message = "Estado invalido." });
            }

            query = query.Where(t => t.Estado == parsedStatus);
        }

        var tasks = await query
            .OrderByDescending(t => t.FechaCreacion)
            .Select(t => new TaskOutputDto(
                t.Id,
                t.Titulo,
                t.Descripcion,
                t.Estado.ToApiValue(),
                t.IdUsuario,
                t.FechaCreacion))
            .ToListAsync();

        return Ok(tasks);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TaskOutputDto>> GetTaskById(int id)
    {
        var task = await dbContext.Tasks.AsNoTracking()
            .Where(t => t.Id == id)
            .Select(t => new TaskOutputDto(
                t.Id,
                t.Titulo,
                t.Descripcion,
                t.Estado.ToApiValue(),
                t.IdUsuario,
                t.FechaCreacion))
            .FirstOrDefaultAsync();

        return task is null
            ? NotFound(new { error = "TASK_NOT_FOUND", message = $"No existe la tarea con id {id}." })
            : Ok(task);
    }

    [HttpPost]
    public async Task<ActionResult<TaskOutputDto>> CreateTask([FromBody] CreateTaskInputDto request)
    {
        if (!TaskStatusExtensions.TryParseStatus(request.Estado, out var parsedStatus))
        {
            return BadRequest(new { error = "INVALID_STATUS", message = "Estado invalido." });
        }

        var userExists = await dbContext.Users.AnyAsync(u => u.Id == request.IdUsuario);
        if (!userExists)
        {
            return BadRequest(new { error = "USER_NOT_FOUND", message = "El usuario indicado no existe." });
        }

        var task = new TaskItem
        {
            Titulo = request.Titulo.Trim(),
            Descripcion = request.Descripcion?.Trim(),
            Estado = parsedStatus,
            IdUsuario = request.IdUsuario,
            FechaCreacion = DateTime.UtcNow
        };

        dbContext.Tasks.Add(task);
        await dbContext.SaveChangesAsync();

        var dto = new TaskOutputDto(task.Id, task.Titulo, task.Descripcion, task.Estado.ToApiValue(), task.IdUsuario, task.FechaCreacion);
        return CreatedAtAction(nameof(GetTaskById), new { id = task.Id }, dto);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<TaskOutputDto>> UpdateTask(int id, [FromBody] UpdateTaskInputDto request)
    {
        if (!TaskStatusExtensions.TryParseStatus(request.Estado, out var parsedStatus))
        {
            return BadRequest(new { error = "INVALID_STATUS", message = "Estado invalido." });
        }

        var task = await dbContext.Tasks.FirstOrDefaultAsync(t => t.Id == id);
        if (task is null)
        {
            return NotFound(new { error = "TASK_NOT_FOUND", message = $"No existe la tarea con id {id}." });
        }

        var userExists = await dbContext.Users.AnyAsync(u => u.Id == request.IdUsuario);
        if (!userExists)
        {
            return BadRequest(new { error = "USER_NOT_FOUND", message = "El usuario indicado no existe." });
        }

        task.Titulo = request.Titulo.Trim();
        task.Descripcion = request.Descripcion?.Trim();
        task.Estado = parsedStatus;
        task.IdUsuario = request.IdUsuario;

        await dbContext.SaveChangesAsync();

        var dto = new TaskOutputDto(task.Id, task.Titulo, task.Descripcion, task.Estado.ToApiValue(), task.IdUsuario, task.FechaCreacion);
        return Ok(dto);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteTask(int id)
    {
        var task = await dbContext.Tasks.FirstOrDefaultAsync(t => t.Id == id);
        if (task is null)
        {
            return NotFound(new { error = "TASK_NOT_FOUND", message = $"No existe la tarea con id {id}." });
        }

        dbContext.Tasks.Remove(task);
        await dbContext.SaveChangesAsync();
        return NoContent();
    }
}
