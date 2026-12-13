import { useState } from 'react'
import { useSesion } from '../sesion/SesionContext.jsx'

// Pantalla de ingreso.
export default function Login() {
  const { entrar } = useSesion()
  const [usuario, setUsuario] = useState('')
  const [clave, setClave] = useState('')
  const [error, setError] = useState('')
  const [enviando, setEnviando] = useState(false)

  async function alEnviar(evento) {
    evento.preventDefault()
    setEnviando(true)
    const resultado = await entrar(usuario, clave)
    if (!resultado.exito) setError(resultado.mensaje)
    setEnviando(false)
  }

  return (
    <div className="login">
      <form className="tarjeta login-tarjeta" onSubmit={alEnviar}>
        <span className="marca">AgroCaja</span>
        <h1>Ingresar</h1>

        <label>
          Usuario
          <input value={usuario} onChange={(e) => setUsuario(e.target.value)} autoFocus required />
        </label>
        <label>
          Clave
          <input type="password" value={clave} onChange={(e) => setClave(e.target.value)} required />
        </label>

        {error && <p className="aviso error">{error}</p>}

        <button className="boton" disabled={enviando}>{enviando ? 'Ingresando…' : 'Ingresar'}</button>
        <p className="ayuda">Demo: <b>admin</b> / Admin123! · <b>cajero</b> / Cajero123!</p>
      </form>
    </div>
  )
}
