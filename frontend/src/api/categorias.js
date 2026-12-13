import { pedir } from './cliente.js'

// Las llamadas de categorías, una por cada ruta del CategoriasController.
export const listarCategorias = () => pedir('/api/categorias')

export const crearCategoria = (nombre) =>
  pedir('/api/categorias', { metodo: 'POST', cuerpo: { nombre } })

export const renombrarCategoria = (id, nombre) =>
  pedir(`/api/categorias/${id}`, { metodo: 'PUT', cuerpo: { nombre } })

export const cambiarEstadoCategoria = (id, activo) =>
  pedir(`/api/categorias/${id}/estado`, { metodo: 'PATCH', cuerpo: { activo } })
