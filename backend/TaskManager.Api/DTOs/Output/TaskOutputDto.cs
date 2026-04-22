namespace TaskManager.Api.DTOs.Output;

public record TaskOutputDto(
    int Id,
    string Titulo,
    string? Descripcion,
    string Estado,
    int IdUsuario,
    DateTime FechaCreacion);
