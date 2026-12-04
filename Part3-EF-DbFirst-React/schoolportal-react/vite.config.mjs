import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

// This React app (EF Core Database First) is served by the ONE shared Web API at /part3/.
// `npm run build` writes it into SchoolPortal.Api/wwwroot/part3.
export default defineConfig({
    plugins: [react()],
    base: '/part3/',
    build: {
        outDir: '../../SchoolPortal.Api/wwwroot/part3',
        emptyOutDir: true
    },
    // `npm run dev` (optional): React on http://localhost:5173, API calls forwarded to IIS Express
    server: {
        port: 5173,
        proxy: {
            '/api': { target: 'https://localhost:44312', changeOrigin: true, secure: false }
        }
    }
});
