import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

// This React app (EF Core Code First) is served by the ONE shared Web API at /part2/.
// `npm run build` writes it into SchoolPortal.Api/wwwroot/part2.
export default defineConfig({
    plugins: [react()],
    base: '/part2/',
    build: {
        outDir: '../../SchoolPortal.Api/wwwroot/part2',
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
