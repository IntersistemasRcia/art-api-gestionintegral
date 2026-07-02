# Configuración de wwwroot - Archivos Estáticos

## Estructura de Carpetas

La carpeta `wwwroot` se ha creado en el proyecto `api` para servir archivos estáticos como imágenes, CSS, JavaScript, etc.

```
api/
  ├── wwwroot/
  │   └── images/
  │       ├── art-logo.svg          # Logo de ART
  │       ├── srt-logo.svg          # Logo de SRT
  │       ├── srt-pagina.svg        # Imagen SRT Página
  │       └── srt-telefono.svg      # Imagen SRT Teléfono
  ├── Controllers/
  ├── Program.cs
  └── api.csproj
```

## Cómo Usar

### 1. Agregar Imágenes

Coloca tus archivos de imagen en la carpeta `api/wwwroot/images/`:
- Archivos SVG recomendados para mejor escalabilidad en PDF
- También soporta PNG, JPG, GIF

### 2. Configuración en appsettings.json

```json
{
  "Parametros": {
    "ARTLogoSRC": "/images/art-logo.svg",
    "ARTDireccionCalleNombre": "San Martín",
    "ARTDireccionCalleAltura": "588",
    "ARTDireccionLocalidad": "C.A.B.A.",
    "ARTDireccionProvincia": "Buenos Aires",
    "ARTAtencionClientesTelefono": "0800-333-2786",
    "ARTAtencionClientesCorreo": "atencion.clientes@artmutualrural.org.ar",
    "SRTPaginaSRC": "/images/srt-pagina.svg",
    "SRTTelefonoSRC": "/images/srt-telefono.svg",
    "SRTLogoSRC": "/images/srt-logo.svg"
  }
}
```

### 3. Acceder a los Archivos

Las imágenes son accesibles en:
- `http://localhost:5000/images/art-logo.svg`
- `http://localhost:5000/images/srt-logo.svg`
- etc.

## En la Generación de PDF

El handler `PresentacionGetConstanciaHandler` automáticamente:

1. Lee la configuración de `appsettings.json`
2. Si no encuentra la configuración, usa valores por defecto (`/images/...`)
3. Reemplaza los placeholders en el HTML
4. iTextSharp convierte las rutas `/images/...` en URLs absolutas
5. Durante la conversión HTML→PDF, descarga y embebe las imágenes en el PDF

## Cambios en Program.cs

Se agregó la línea:
```csharp
app.UseStaticFiles(); // Servir archivos de wwwroot
```

Esto permite que ASP.NET Core sirva automáticamente los archivos desde `wwwroot/`.

## Notas Importantes

- ⚠️ iTextSharp requiere URLs absolutas para descargar imágenes desde el HTML
- ✅ Se usan rutas relativas (`/images/...`) que iTextSharp convierte automáticamente
- ✅ Las imágenes SVG son ideales para PDFs (escalables y livianas)
- 💡 Considera usar una CDN en producción para las imágenes

## Ejemplo de Estructura .gitignore

```
# No rastrear archivos grandes de imágenes (opcional)
# wwwroot/images/*.png
# wwwroot/images/*.jpg
```

Si quieres que Git rastree las imágenes, simplemente agrega los archivos normalmente.
