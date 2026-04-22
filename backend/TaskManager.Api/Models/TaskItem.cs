namespace TaskManager.Api.Models;

public class TaskItem
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public TaskItemStatus Estado { get; set; } = TaskItemStatus.Pendiente;
    public int IdUsuario { get; set; }
    public User? Usuario { get; set; }
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
}
