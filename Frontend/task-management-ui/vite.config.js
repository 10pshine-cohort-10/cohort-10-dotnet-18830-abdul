import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173, // backend ke CORS mein yahi port allow hai
    strictPort: true,
  },
  // "npm run preview" bhi isi port par, taake backend ka CORS (5173) dono ke liye kaam kare
  preview: {
    port: 5173,
    strictPort: true,
  },
})
