import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],

  server: {
    // Certifique-se de que o host está aberto, especialmente no Docker
    host: true, 
    watch: {
        usePolling: true,
    },
    proxy: {
      // Quando o frontend chamar '/api'
      '/api': {
        // Redirecionar para o endereço do backend DENTRO DA REDE DOCKER
        // O nome do serviço do backend no docker-compose é 'backend' e a porta é 8080 (interna do contêiner)
        target: 'http://backend:8080', 
        changeOrigin: true,
        secure: false,
        // Reescreve a URL removendo '/api' se a API não espera '/api' no caminho
        // Se seus controllers ASP.NET Core usam '[Route("api/[controller]")], talvez você não precise desta linha.
        // rewrite: (path) => path.replace(/^\/api/, ''), 
      },
    },
  },
})
