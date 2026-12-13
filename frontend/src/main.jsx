import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import { SesionProvider } from './sesion/SesionContext.jsx'
import App from './App.jsx'
import './index.css'

// Punto de entrada: envuelve la app con la sesión para que cualquier pantalla sepa quién entró.
createRoot(document.getElementById('root')).render(
  <StrictMode>
    <SesionProvider>
      <App />
    </SesionProvider>
  </StrictMode>,
)
