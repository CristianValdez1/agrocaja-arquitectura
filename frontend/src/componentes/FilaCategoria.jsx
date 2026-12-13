import { useState } from 'react'

// Una fila de la tabla. Se puede editar el nombre en el mismo lugar.
export default function FilaCategoria({ categoria, gestiona, alRenombrar, alCambiarEstado }) {
  const [editando, setEditando] = useState(false)
  const [nombre, setNombre] = useState(categoria.nombre)

  async function guardar() {
    if (await alRenombrar(nombre)) setEditando(false)
  }

  return (
    <tr className={categoria.activo ? '' : 'inactiva'}>
      <td>
        {editando ? (
          <input value={nombre} onChange={(e) => setNombre(e.target.value)} autoFocus />
        ) : (
          categoria.nombre
        )}
      </td>
      <td>
        <span className={`estado ${categoria.activo ? 'activa' : ''}`}>
          {categoria.activo ? 'Activa' : 'Inactiva'}
        </span>
      </td>
      {gestiona && (
        <td className="derecha acciones">
          {editando ? (
            <>
              <button className="boton" onClick={guardar}>Guardar</button>
              <button className="boton secundario" onClick={() => { setEditando(false); setNombre(categoria.nombre) }}>
                Cancelar
              </button>
            </>
          ) : (
            <>
              <button className="boton secundario" onClick={() => setEditando(true)}>Renombrar</button>
              <button className="boton secundario" onClick={alCambiarEstado}>
                {categoria.activo ? 'Desactivar' : 'Activar'}
              </button>
            </>
          )}
        </td>
      )}
    </tr>
  )
}
