import { defineConfig } from "vitest/config";
import react from "@vitejs/plugin-react";
import tailwindcss from "@tailwindcss/vite";

// https://vite.dev/config/
export default defineConfig({
  plugins: [react(), tailwindcss()],
  test: {
    environment: "jsdom",
    setupFiles: "./test/setup.js",
  },
  optimizeDeps: {
    include: [
      "@lit/react",
      "@justeattakeaway/pie-webc/react/button",
      "@justeattakeaway/pie-webc/react/card",
      "@justeattakeaway/pie-webc/react/spinner",
      "@justeattakeaway/pie-webc/react/tag",
      "@justeattakeaway/pie-webc/react/text-input",
    ],
  },
});
