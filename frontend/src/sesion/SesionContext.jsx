import { createContext, useContext, useEffect, useState } from 'react'
import { guardarToken, pedir, refrescarSesion } from '../api/cliente.js'

// Contexto = un dato compartido por toda la app sin pasarlo de componente en componente.
// Aquí vive la sesión: quién entró y qué permisos tiene.
const SesionContext = createContext(null)

export function SesionProvider({ children }) {
  const [sesion, setSesion] = useState(null)
  const [cargando, setCargando] = useState(true)

  // Al abrir la página: si la cookie de refresco sigue viva, se recupera la sesión.
  useEffect(() => {
    refrescarSesion()
      .then(setSesion)
      .finally(() => setCargando(false))
  }, [])

  async function entrar(nombreUsuario, clave) {
    const resultado = await pedir('/api/auth/login', { metodo: 'POST', cuerpo: { nombreUsuario, clave } }, false)
    if (resultado.exito) {
      guardarToken(resultado.datos.token)
      setSesion(resultado.datos)
    }
    return resultado
  }

  async function salir() {
    await pedir('/api/auth/salir', { metodo: 'POST' }, false)
    guardarToken(null)
    setSesion(null)
  }

  // Para mostrar u ocultar botones. La Api igual lo valida: esto es solo comodidad.
  const puede = (permiso) => sesion?.permisos.includes(permiso) ?? false

  return (
    <SesionContext.Provider value={{ sesion, cargando, entrar, salir, puede }}>
      {children}
    </SesionContext.Provider>
  )
}

export const useSesion = () => useContext(SesionContext)
