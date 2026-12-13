import { useState } from 'react'

// Campo + botón para crear una categoría.
export default function FormularioCategoria({ alGuardar }) {
  const [nombre, setNombre] = useState('')

  async function alEnviar(evento) {
    evento.preventDefault()
    if (await alGuardar(nombre)) setNombre('')
  }

  return (
    <form className="formulario" onSubmit={alEnviar}>
      <input placeholder="Nueva categoría" value={nombre} onChange={(e) => setNombre(e.target.value)} />
      <button className="boton">Agregar</button>
    </form>
  )
}
