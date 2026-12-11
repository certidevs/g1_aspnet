# Rama `uiux`: mejora visual opcional

Os hemos preparado esta rama como regalo para la presentación. Es **opcional**: podéis fusionarla o ignorarla, y vuestra app funciona igual en los dos casos.

## Qué cambia y por qué

- **Logo y favicon**: una percha con corazón amarillo y el nombre CorporaDress, con los colores del manual de Fundación Adecco que ya elegisteis (turquesa, amarillo, Georgia y Arial).
- **Barra superior** con logo, enlaces en píldora y botón de tema solo con icono.
- **Cabeceras de página** comunes en todos los listados, y una versión más ligera en fichas y formularios.
- **Vestuario**: las tarjetas muestran la foto de la prenda o, si no tiene, la ilustración de su categoría. Los datos se leen mejor y "Reservar" destaca en amarillo.
- **Filtros, tablas y etiquetas de estado** con los pasteles del manual.
- **Inicio de sesión y registro** con panel de marca.
- **Pie de página** que explica el proyecto.
- Se quita el bloque de pruebas ("Prueba:") del listado de prendas.

No se toca ningún controlador, modelo, servicio, ruta ni nombre de campo.

## Archivos

- Nuevos: `wwwroot/css/uiux.css`, `wwwroot/images/brand/*.svg`, `docs/uiux.md`
- Modificados: `Views/Shared/_Layout.cshtml`, `Views/Account/Login.cshtml`, `Views/Account/Register.cshtml`, `Views/ClothingItems/Index.cshtml`, `Views/ClothingItems/Details.cshtml`

Casi todo el estilo está en `uiux.css`, que se carga después de `site.css`. Si algo no os gusta, cambiadlo allí.

## Cómo fusionarla

```bash
git checkout main && git pull && git merge origin/uiux
```

Si hay conflictos, suelen estar en las vistas: conservad vuestro código y añadid las clases `cd-...` de la rama.
