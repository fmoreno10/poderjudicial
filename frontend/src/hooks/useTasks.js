import { useCallback, useEffect, useState } from 'react';

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5135';

export const TASK_STATUS = [
  'pendiente',
  'en progreso',
  'completada',
];

async function parseError(response) {
  try {
    const data = await response.json();
    return data.message ?? 'Ocurrio un error en la solicitud.';
  } catch {
    return 'Ocurrio un error en la solicitud.';
  }
}

export function useTasks() {
  const [tasks, setTasks] = useState([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');
  const [statusFilter, setStatusFilter] = useState('');

  const fetchTasks = useCallback(async (status = '') => {
    setLoading(true);
    setError('');

    try {
      const query = status ? `?status=${encodeURIComponent(status)}` : '';
      const response = await fetch(`${API_BASE_URL}/api/tasks${query}`);

      if (!response.ok) {
        throw new Error(await parseError(response));
      }

      const data = await response.json();
      setTasks(data);
    } catch (fetchError) {
      setError(fetchError.message);
    } finally {
      setLoading(false);
    }
  }, []);

  const createTask = useCallback(async (payload) => {
    setError('');
    const response = await fetch(`${API_BASE_URL}/api/tasks`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(payload),
    });

    if (!response.ok) {
      throw new Error(await parseError(response));
    }

    await fetchTasks(statusFilter);
  }, [fetchTasks, statusFilter]);

  const updateTask = useCallback(async (id, payload) => {
    setError('');
    const response = await fetch(`${API_BASE_URL}/api/tasks/${id}`, {
      method: 'PUT',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(payload),
    });

    if (!response.ok) {
      throw new Error(await parseError(response));
    }

    await fetchTasks(statusFilter);
  }, [fetchTasks, statusFilter]);

  const deleteTask = useCallback(async (id) => {
    setError('');
    const response = await fetch(`${API_BASE_URL}/api/tasks/${id}`, {
      method: 'DELETE',
    });

    if (!response.ok) {
      throw new Error(await parseError(response));
    }

    await fetchTasks(statusFilter);
  }, [fetchTasks, statusFilter]);

  useEffect(() => {
    fetchTasks(statusFilter);
  }, [fetchTasks, statusFilter]);

  return {
    tasks,
    loading,
    error,
    statusFilter,
    setStatusFilter,
    createTask,
    updateTask,
    deleteTask,
    refresh: () => fetchTasks(statusFilter),
  };
}
