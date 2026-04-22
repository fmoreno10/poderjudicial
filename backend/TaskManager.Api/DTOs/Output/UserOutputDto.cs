namespace TaskManager.Api.DTOs.Output;

public record UserOutputDto(
    int Id,
    string Nombre,
    string Email,
    DateTime FechaCreacion);
