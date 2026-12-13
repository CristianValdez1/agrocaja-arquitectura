import { useSesion } from './sesion/SesionContext.jsx'
import Login from './paginas/Login.jsx'
import Categorias from './paginas/Categorias.jsx'

// Sin sesión se ve el ingreso; con sesión, la pantalla de categorías.
export default function App() {
  const { sesion, cargando, salir } = useSesion()

  if (cargando) return <p className="cargando">Cargando…</p>
  if (!sesion) return <Login />

  return (
    <div className="app">
      <header className="barra">
        <span className="marca">AgroCaja</span>
        <div className="usuario">
          <span>
            {sesion.nombreCompleto} <small>{sesion.rol}</small>
          </span>
          <button className="boton secundario" onClick={salir}>Salir</button>
        </div>
      </header>
      <main className="contenido">
        <Categorias />
      </main>
    </div>
  )
}
