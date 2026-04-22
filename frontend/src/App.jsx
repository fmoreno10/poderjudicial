import { useMemo, useState } from 'react';
import { USERS, nombreUsuario } from './data/users';
import { TASK_STATUS, useTasks } from './hooks/useTasks';
import './App.css';

const emptyForm = {
  titulo: '',
  descripcion: '',
  estado: 'pendiente',
  idUsuario: 1,
};

function App() {
  const { tasks, loading, error, statusFilter, setStatusFilter, createTask, updateTask, deleteTask } = useTasks();
  const [form, setForm] = useState(emptyForm);
  const [editingId, setEditingId] = useState(null);
  const [submitError, setSubmitError] = useState('');

  const title = useMemo(
    () => (editingId ? `Editar tarea #${editingId}` : 'Nueva tarea'),
    [editingId],
  );

  const handleChange = (event) => {
    const { name, value } = event.target;
    setForm((prev) => ({
      ...prev,
      [name]: name === 'idUsuario' ? Number(value) : value,
    }));
  };

  const handleEdit = (task) => {
    setEditingId(task.id);
    setForm({
      titulo: task.titulo,
      descripcion: task.descripcion ?? '',
      estado: task.estado,
      idUsuario: task.idUsuario,
    });
    setSubmitError('');
  };

  const resetForm = () => {
    setEditingId(null);
    setForm(emptyForm);
    setSubmitError('');
  };

  const handleSubmit = async (event) => {
    event.preventDefault();
    setSubmitError('');

    try {
      if (editingId) {
        await updateTask(editingId, form);
      } else {
        await createTask(form);
      }

      resetForm();
    } catch (submitErr) {
      setSubmitError(submitErr.message);
    }
  };

  const handleDelete = async (id) => {
    try {
      await deleteTask(id);
      if (editingId === id) {
        resetForm();
      }
    } catch (deleteErr) {
      setSubmitError(deleteErr.message);
    }
  };

  return (
    <main className="container">
      <h1>Task Manager</h1>

      <section className="card">
        <h2>{title}</h2>
        <form className="task-form" onSubmit={handleSubmit}>
          <label>
            Titulo
            <input
              type="text"
              name="titulo"
              value={form.titulo}
              onChange={handleChange}
              maxLength={200}
              required
            />
          </label>

          <label>
            Descripcion
            <textarea
              name="descripcion"
              value={form.descripcion}
              onChange={handleChange}
              maxLength={1000}
              rows={4}
            />
          </label>

          <div className="row">
            <label>
              Estado
              <select name="estado" value={form.estado} onChange={handleChange}>
                {TASK_STATUS.map((status) => (
                  <option key={status} value={status}>
                    {status}
                  </option>
                ))}
              </select>
            </label>

            <label>
              Usuario
              <select name="idUsuario" value={form.idUsuario} onChange={handleChange} required>
                {!USERS.some((u) => u.id === form.idUsuario) ? (
                  <option value={form.idUsuario}>{nombreUsuario(form.idUsuario)}</option>
                ) : null}
                {USERS.map((u) => (
                  <option key={u.id} value={u.id}>
                    {u.nombre}
                  </option>
                ))}
              </select>
            </label>
          </div>

          <div className="actions">
            <button type="submit">{editingId ? 'Guardar cambios' : 'Crear tarea'}</button>
            {editingId ? (
              <button type="button" className="secondary" onClick={resetForm}>
                Cancelar edicion
              </button>
            ) : null}
          </div>
        </form>
        {submitError ? <p className="error">{submitError}</p> : null}
      </section>

      <section className="card">
        <div className="tasks-head">
          <h2>Listado de tareas</h2>
          <label>
            Filtrar por estado
            <select value={statusFilter} onChange={(event) => setStatusFilter(event.target.value)}>
              <option value="">Todos</option>
              {TASK_STATUS.map((status) => (
                <option key={status} value={status}>
                  {status}
                </option>
              ))}
            </select>
          </label>
        </div>

        {loading ? <p>Cargando tareas...</p> : null}
        {error ? <p className="error">{error}</p> : null}

        {!loading && !error && tasks.length === 0 ? <p>No hay tareas para mostrar.</p> : null}

        <ul className="task-list">
          {tasks.map((task) => (
            <li key={task.id}>
              <div>
                <h3>{task.titulo}</h3>
                <p>{task.descripcion || 'Sin descripcion'}</p>
                <small>
                  Estado: {task.estado} | Usuario: {nombreUsuario(task.idUsuario)}
                </small>
              </div>
              <div className="actions">
                <button type="button" onClick={() => handleEdit(task)}>
                  Editar
                </button>
                <button type="button" className="danger" onClick={() => handleDelete(task.id)}>
                  Eliminar
                </button>
              </div>
            </li>
          ))}
        </ul>
      </section>
    </main>
  );
}

export default App;
