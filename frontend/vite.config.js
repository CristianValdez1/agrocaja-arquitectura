import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

// En desarrollo, Vite reenvía /api al backend (.NET en el puerto 5051).
// Así el frontend y la Api parecen el mismo sitio y la cookie de sesión funciona sin CORS.
export default defineConfig({
  plugins: [react()],
  server: {
    proxy: {
      '/api': 'http://localhost:5051',
    },
  },
})
