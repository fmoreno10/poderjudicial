namespace TaskManager.Api.DTOs;

public record TaskDto(
    int Id,
    string Titulo,
    string? Descripcion,
    string Estado,
    int IdUsuario,
    DateTime FechaCreacion
);
