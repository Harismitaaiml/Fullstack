import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

// `npm run build` writes the finished app into the Web API's wwwroot folder,
// so IIS Express serves the React app and the API from the same address.
export default defineConfig({
    plugins: [react()],
    build: {
        outDir: '../SchoolPortalDbFirst.Api/wwwroot',
        emptyOutDir: true
    },
    // `npm run dev` (optional): React on http://localhost:5173, API calls forwarded to IIS Express
    server: {
        port: 5173,
        proxy: {
            '/api': { target: 'https://localhost:44314', changeOrigin: true, secure: false }
        }
    }
});
