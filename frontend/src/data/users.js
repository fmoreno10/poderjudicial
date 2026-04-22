/** Coincide con `database/seed.sql` (tabla Users). */
export const USERS = [
  { id: 1, nombre: 'Ana Perez' },
  { id: 2, nombre: 'Carlos Ruiz' },
  { id: 3, nombre: 'Lucia Gomez' },
];

export function nombreUsuario(id) {
  return USERS.find((u) => u.id === id)?.nombre ?? `Usuario #${id}`;
}
