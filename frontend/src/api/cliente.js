// Única puerta del frontend hacia la Api.
// Guarda el token corto en memoria (no en localStorage) y, si vence, lo renueva con la cookie.

let token = null

export function guardarToken(nuevo) {
  token = nuevo
}

// Pide un token nuevo usando la cookie HttpOnly. Devuelve la sesión o null.
export async function refrescarSesion() {
  const respuesta = await fetch('/api/auth/refrescar', { method: 'POST' })
  if (!respuesta.ok) return null
  const resultado = await respuesta.json()
  token = resultado.datos.token
  return resultado.datos
}

// fetch con el token. Devuelve siempre { exito, mensaje, datos }, como el ResultadoOperacion del backend.
export async function pedir(ruta, { metodo = 'GET', cuerpo } = {}, reintento = true) {
  const respuesta = await fetch(ruta, {
    method: metodo,
    headers: {
      'Content-Type': 'application/json',
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
    },
    body: cuerpo ? JSON.stringify(cuerpo) : undefined,
  })

  // 401 = el token venció: se renueva una sola vez y se repite la petición.
  if (respuesta.status === 401 && reintento && (await refrescarSesion())) {
    return pedir(ruta, { metodo, cuerpo }, false)
  }

  if (respuesta.status === 204) return { exito: true, mensaje: '', datos: null }

  try {
    return await respuesta.json()
  } catch {
    return { exito: false, mensaje: 'No se pudo conectar con el servidor.', datos: null }
  }
}
