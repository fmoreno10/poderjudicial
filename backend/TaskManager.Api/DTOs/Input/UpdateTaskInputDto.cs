using System.ComponentModel.DataAnnotations;

namespace TaskManager.Api.DTOs.Input;

public class UpdateTaskInputDto
{
    [Required]
    [MaxLength(200)]
    public string Titulo { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Descripcion { get; set; }

    [Required]
    [RegularExpression("^(pendiente|en progreso|completada)$")]
    public string Estado { get; set; } = "pendiente";

    [Range(1, int.MaxValue)]
    public int IdUsuario { get; set; }
}
