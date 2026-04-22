using TaskManager.Api.Models;

namespace TaskManager.Api.Extensions;

public static class TaskStatusExtensions
{
    public static bool TryParseStatus(string rawStatus, out TaskItemStatus status)
    {
        status = rawStatus.Trim().ToLowerInvariant() switch
        {
            "pendiente" => TaskItemStatus.Pendiente,
            "en progreso" => TaskItemStatus.EnProgreso,
            "completada" => TaskItemStatus.Completada,
            _ => default
        };

        return rawStatus.Trim().ToLowerInvariant() is "pendiente" or "en progreso" or "completada";
    }

    public static string ToApiValue(this TaskItemStatus status)
    {
        return status switch
        {
            TaskItemStatus.Pendiente => "pendiente",
            TaskItemStatus.EnProgreso => "en progreso",
            TaskItemStatus.Completada => "completada",
            _ => "pendiente"
        };
    }
}
