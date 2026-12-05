# Documentación del código (rama de muestra)

Esta carpeta genera la documentación del código con DocFX a partir de los comentarios `///`.
Esta rama es solo de muestra y no se une a `main`.

## Generar el sitio

1. Instalar DocFX (una sola vez): `dotnet tool install -g docfx`
2. Desde la carpeta `documentacion`: `docfx docfx.json --serve`
3. Abrir http://localhost:8080 en el navegador.
