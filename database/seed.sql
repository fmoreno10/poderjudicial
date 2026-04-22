USE TaskManagerDb;
GO

INSERT INTO dbo.Users (nombre, email)
VALUES
('Ana Perez', 'ana.perez@example.com'),
('Carlos Ruiz', 'carlos.ruiz@example.com'),
('Lucia Gomez', 'lucia.gomez@example.com');
GO

INSERT INTO dbo.Tasks (titulo, descripcion, estado, id_usuario)
VALUES
('Configurar backend', 'Crear API REST en ASP.NET Core', 'en progreso', 1),
('Definir modelo de datos', 'Crear tablas Users y Tasks en SQL Server', 'completada', 1),
('Implementar hook useTasks', 'Encapsular fetch y estados en React', 'pendiente', 2),
('Crear formulario de tareas', 'Permitir crear y editar tareas', 'en progreso', 2),
('Agregar filtro por estado', 'Filtrar por pendiente/en progreso/completada', 'pendiente', 3),
('Documentar proyecto', 'Escribir README con instrucciones de ejecucion local', 'pendiente', 3);
GO
