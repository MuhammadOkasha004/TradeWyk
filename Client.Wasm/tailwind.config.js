/** @type {import('tailwindcss').Config} */
module.exports = {
  content: [
    "./wwwroot/**/*.html",
    "./Auth/**/*.razor",
    "./Layout/**/*.razor",
    "./Components/**/*.razor",
    "./Pages/**/*.razor",
    "./ClientServices/**/*.razor",
  ],
  safelist: [
    'bg-card-hover',
    'bg-soft-green',
    'bg-icon-bg',
  ],
  theme: {
    extend: {
      colors: {
        tradewyk: {
          50: '#ecfdf5',
          100: '#d1fae5',
          200: '#a7f3d0',
          300: '#6ee7b7',
          400: '#34d399',
          500: '#10b981',
          600: '#059669',
          700: '#047857',
          800: '#065f46',
          900: '#064e3b',
        },
      },
    },
  },
  plugins: [],
};
