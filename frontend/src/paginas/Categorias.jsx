import { useEffect, useState } from 'react'
import { useSesion } from '../sesion/SesionContext.jsx'
import {
  cambiarEstadoCategoria,
  crearCategoria,
  listarCategorias,
  renombrarCategoria,
} from '../api/categorias.js'
import FormularioCategoria from '../componentes/FormularioCategoria.jsx'
import FilaCategoria from '../componentes/FilaCategoria.jsx'

// Pantalla de categorías: lista, crear, renombrar y activar/desactivar.
export default function Categorias() {
  const { puede } = useSesion()
  const gestiona = puede('categorias.gestionar')

  const [categorias, setCategorias] = useState([])
  const [aviso, setAviso] = useState(null) // { tipo: 'ok' | 'error', texto }

  async function cargar() {
    const resultado = await listarCategorias()
    if (resultado.exito) setCategorias(resultado.datos)
    else setAviso({ tipo: 'error', texto: resultado.mensaje })
  }

  useEffect(() => {
    cargar()
  }, [])

  // Todas las acciones siguen el mismo camino: llamar a la Api, mostrar el mensaje y recargar.
  async function ejecutar(accion) {
    const resultado = await accion()
    setAviso({ tipo: resultado.exito ? 'ok' : 'error', texto: resultado.mensaje })
    if (resultado.exito) await cargar()
    return resultado.exito
  }

  const activas = categorias.filter((c) => c.activo).length

  return (
    <section>
      <div className="encabezado">
        <div>
          <h1>Categorías</h1>
          <p className="ayuda">{activas} activas de {categorias.length}</p>
        </div>
        {gestiona && <FormularioCategoria alGuardar={(nombre) => ejecutar(() => crearCategoria(nombre))} />}
      </div>

      {aviso && <p className={`aviso ${aviso.tipo}`}>{aviso.texto}</p>}

      <div className="tarjeta">
        <table>
          <thead>
            <tr>
              <th>Nombre</th>
              <th>Estado</th>
              {gestiona && <th className="derecha">Acciones</th>}
            </tr>
          </thead>
          <tbody>
            {categorias.map((categoria) => (
              <FilaCategoria
                key={categoria.id}
                categoria={categoria}
                gestiona={gestiona}
                alRenombrar={(nombre) => ejecutar(() => renombrarCategoria(categoria.id, nombre))}
                alCambiarEstado={() => ejecutar(() => cambiarEstadoCategoria(categoria.id, !categoria.activo))}
              />
            ))}
            {categorias.length === 0 && (
              <tr>
                <td colSpan={3} className="vacio">Todavía no hay categorías.</td>
              </tr>
            )}
          </tbody>
        </table>
      </div>
    </section>
  )
}
