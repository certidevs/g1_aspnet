# GRUPO 1 - CorporaDress

## 1. Resumen

- **De qué va la aplicación:** Gestión de ropero solidario.
- **Roles de usuario y qué puede hacer cada uno:**

  **Usuario:**
  - Puede crear reservas.

  **Admin:**
  - Controla las donaciones, las reservas, las oficinas y las prendas de ropa.

- **Integrantes:** Joel, Jordi, César y Toni.

## Estado del proyecto: qué está hecho

Los puntos marcados salen de lo que el código pegado ya cubre; los datos demo no se pueden comprobar desde ahí y quedan como estaban.

### ClothingItem

- Admin
    - [ ] Crear prendas.
    - [x] Editar prendas (Cancelar de Crear vuelve al índice; el botón Reservar llama a la acción de Reservas con el id).
    - [x] Eliminar prendas.
    - [x] Validaciones de campos obligatorios: nombre, categoría, sede, material y tipo de talla (están en el modelo).
    - [ ] Validar a mano que Size sea válido según SizeType.
    - [ ] Select de Size dinámico según SizeType.
    - [ ] Retirar prendas desde el detalle (la acción `Retire` existe, pero no hay botón y no tiene `[Authorize]`).
    - [ ] Recuperar prendas (retirada → disponible).
- Usuario
    - [x] Listar prendas y consultar su detalle.
    - [ ] Colores de los chips de disponibilidad.
    - [ ] Ordenación (el controlador ya admite `sortBy`; falta en la vista).
    - [ ] Limpiar filtros.
    - [ ] Paginación.
    - [ ] Tarjetas en vez de tabla.
    - [ ] Filtro de disponibilidad con solo "Todos" y "Disponibles".

### Categories

- Anónimo y usuario
    - [x] Listar y consultar categorías, con filtros y paginación.
    - [ ] Ordenación.
- Admin
    - [x] Crear, editar y eliminar categorías, con el nombre obligatorio.

### Donations

- Admin
    - [x] Consultar, crear y editar donaciones.
    - [x] Paginación y ordenación.
    - [x] Filtrar el listado.
    - [ ] Cambiar el texto "Hay X donaciones" por "Se han encontrado X donaciones con este filtro".

### Location

- Anónimo y usuario
    - [x] Consultar las oficinas y ver su detalle.
    - [x] Paginación.
    - [ ] Ordenación.
    - [ ] Ocultar el estado, y que solo se muestren las activas.
    - [ ] Añadir a los datos demo oficinas no activas.
- Admin
    - [x] Crear oficinas, con nombre, ciudad y dirección obligatorios.

### Reservation

- Anónimo
    - [x] Sin acceso.
- Admin
    - [x] Filtrar el listado (prenda, usuario y fechas).
    - [ ] Paginación.
    - [ ] Ordenación.
    - [ ] Colores del chip de estado.
    - [x] Expirar (con un fallo: ver la revisión de código).
    - [x] Marcar recogida.
- Usuario
    - [x] Solo ve sus reservas.
    - [x] La prenda se ve en el listado (el Index ya hace el include).
    - [x] Dispone de la sección de reservas, aunque falta completar visualización y gestión.

### Datos demo

- [ ] Cambiar los nombres de los usuarios demo que no sean "admin" y "user".

## Estado del proyecto: pendiente, errores y MVP

Quedan por cerrar sobre todo la interfaz de reservas, la ordenación y los permisos; la mayoría de los CRUD ya funcionan.

### Pendiente de los CRUD

- ClothingItem
    - [ ] Validar que el tipo de talla concuerde con la talla.
    - [x] Traducir los mensajes de error al español.
    - [x] Añadir filtros.
    - [ ] Cambiar la tabla por tarjetas.
    - [ ] Filtro para Size.
- Categories
    - [x] Añadir ViewBag.
    - [x] Aplicar Trim en la búsqueda por nombre.
    - [x] Quitar el filtro por cantidad (está comentado en la vista; el parámetro sigue en el controlador).
    - [ ] Mejorar la navegación entre categorías y prendas.
- Donations
    - [ ] Permitir volver a la donación después de crear una prenda (está hecho, pero el enlace "Volver a la donación" del detalle de la prenda sale sin id).
- Location
    - [x] Añadir ViewBag y Trim.
    - [x] Convertir la ciudad en un desplegable.
    - [x] Añadir botones de editar y eliminar.
    - [x] Validaciones con expresiones regulares para código postal y teléfono.
    - [ ] Cargar una imagen distinta para cada oficina.
    - [ ] Sustituir el listado de ropa por un listado de categorías.
    - [ ] Acceder desde una categoría al listado de ropa filtrado por categoría y oficina.
    - [ ] Mostrar las categorías en una cuadrícula.
- Reservation
    - [x] Corregir la visualización de las prendas en la tabla del Index.
    - [x] Añadir filtros.
    - [x] Añadir `Authorize` (a nivel de controlador).
    - [x] Excluir al administrador de la lista de usuarios.
    - [x] En el formulario de creación, cargar el listado de usuarios correspondiente.
    - [ ] Revisar los botones de ver y editar.
    - [ ] Sustituir editar y eliminar por cancelar reserva (la acción `Cancel` existe; falta en las vistas).
    - [ ] Añadir un resumen de reservas permitidas debajo del título.
    - [ ] Traducir los mensajes de error al español.
    - [ ] Dejar la edición de reservas para más adelante.

### Errores y cosas a medias

- [ ] Completar los datos demo.
- [ ] Funcionalidad para marcar como atrasado.

### Lógica de negocio para el MVP

- Reservas
    - [ ] Reserva de prendas: la acción `Reserve` existe; falta el límite de reservas activas por usuario.
    - [ ] Cancelación: la acción `Cancel` existe y libera la prenda; falta el botón en las vistas.
    - [x] Recogida de prenda (`SetPickedUp` marca la reserva como recogida y la prenda como entregada).
    - [ ] Caducidad de reservas vencidas: `Expire` existe, pero también afecta a las recogidas y canceladas.
    - [x] Eliminación de reservas, liberando la prenda si la reserva seguía activa.
- Interfaz
    - [x] Botón para reservar desde el detalle de una prenda.
    - [x] Botón para caducar reservas vencidas (en el listado, solo admin).
    - [ ] Botones de gestión en el detalle de la reserva (hay Editar, Eliminar y Marcar recogida; falta Cancelar).

### Qué más falta

- [ ] Validaciones.
- [ ] Permisos.
- [ ] Diseño.
- [ ] Datos de prueba.
- [ ] README.
- [ ] Añadir imágenes a las categorías.
## 6. Reparto por persona

### Joel

- Entidad Reservation.
- Controlador y vistas de Reservation.
- Caducidad de reservas vencidas.
- Botón para caducar reservas vencidas.

### Jordi

- Funcionalidad ClothingItem.
- Entidad Category.
- Controlador y vistas de ClothingItem.
- Reserva de prendas.

### César

- Entidad Location.
- Controlador y vistas de Category.
- Controlador y vistas de Location.
- Recogida de prendas.
- Imágenes del proyecto.

### Toni

- Regenerar la migración inicial.
- Entidad Donation.
- Controlador y vistas de Donation.
- README final y diagrama actualizado.
- Cancelación de reservas.
- Eliminación de reservas.
- Botones de gestión en el detalle de reservas.
- Botón de reserva en el detalle de prendas.

### Trabajo conjunto

- Presentación y demo.

## 7. Si sobra tiempo

- Ideas tras terminar el MVP.
- Revisar la posibilidad de editar reservas.
- Que las reservas caduquen automaticamente
- ¿Hacer que las prendas tengan imágen obligatoriamente?

## 8. Dudas, ruegos y preguntas

## 9. Correcciones del mentor

presentaar el equipo dar paso con nombre  
evitar el tema de la historia, presentar la problematica sin nombrar
crear un dato minimo flujo crear editar elimar
el orden de presentacion, de mas grande a mas pequeño primero sedes -> donaciones -> categorias -> vestuario -> reservas
Explicar mas lo de expirar  -> cambiar el nombre a "liberar caducadas" o simil
colocar los estados de colorinchis
primero admin y luego usuario, hacerlo todo de una, tener dos ventanas abiertas, una con admin y otra con usuario
cambiar el nombre del usuario y el de admin para darle mas personalidad 
añadir review a las reservas, aun que sean de mentirilla, decir que se plantea a futuro

hacer el scroll de la pagina de inicio
eneseñar el modo claro y modo oscuro


## 10. Notas Alan

Para los 4 grupos

Primero haced que el flujo principal funcione de punta a punta. Las funciones nuevas, después.

Seguridad: usad [Authorize] y comprobad en el controlador quién es el dueño del dato. Ocultar un botón no basta.

Diseño: listados en tarjetas con imágenes, inicio distinto según el rol y todos los textos en español.

Cada persona se encarga de una parte, sabe explicarla y sube su primer commit antes del miércoles 2.

Subid cambios pequeños y a menudo, y fusionad pronto para evitar conflictos.

Antes del viernes 4, ensayad la demo completa entrando con cada rol.

Grupo 1: Ropero Solidario Lo que ya tenéis: el proyecto compila y arranca con datos de ejemplo, relaciones entre entidades, roles, CRUDs y una home cuidada. Fallos que hay que corregir

Hay acciones de reservas sin [Authorize]: sin iniciar sesión se pueden ver y crear reservas, y un usuario puede quedarse la reserva de otro.

Al reservar desde el formulario la prenda no queda marcada como reservada.

"Expirar" también cambia reservas ya recogidas.

En el listado de reservas del usuario la columna Prenda sale vacía.

Al editar una prenda sin subir foto, se borra la foto que tenía.

Pendiente de terminar

La acción Reserve del botón "Reservar esta prenda" (el botón ya está puesto).

Fotos en las prendas de ejemplo.

Tareas

Toni: reservar en un clic (usuario de la sesión, comprobar que está disponible y marcarla como reservada) y botón para cancelar.

Joel: proteger las reservas, mostrar la prenda en el listado y que "Expirar" afecte solo a las pendientes o confirmadas.

Jordi: arreglar "volver a la donación" (la vista envía 1 y el controlador espera true/false) y fusionar tu rama feat-clothing-item. Después, catálogo en tarjetas y filtros por categoría desde la home.

César: fotos de las prendas: conservarlas al editar, admitir solo imágenes, añadirlas a los datos de ejemplo (ahora .gitignore impide subirlas) y poner una imagen por defecto.

Entre todos: fechas de ejemplo relativas a hoy, revisar textos y pie de página, README con capturas

NOTAS ALAN 2
Grupo 1: Ropero Solidario (CorporaDress)
Ya funciona: reservar en un clic, marcar la recogida y liberar las caducadas.
Lo más importante

    Fotos: ninguna prenda tiene. Poned fotos en todas, una imagen por defecto y el catálogo en tarjetas.

    El usuario normal ve en "Nueva reserva" los campos Usuario, Estado y Caduca el, y en el detalle de prenda las reservas de esa prenda. Eso es solo para el admin: el usuario reserva desde "Reservar esta prenda" y puede cancelar.

    El admin no puede editar ni confirmar una reserva activa: sale "Prenda no disponible".

    Las reservas de ejemplo caducan entre el 4 y el 7 de diciembre: el día de la demo saldrán caducadas.

Tareas

    Toni: botones Cancelar (usuario) y Confirmar (admin); "Marcar como recogida" solo en pendientes o confirmadas. Fechas de ejemplo relativas a hoy y donantes con nombres realistas.

    Joel: formulario de reserva según el rol (el usuario sin Usuario, Estado ni caducidad; "Nueva reserva" y "Eliminar" solo para el admin) y que el admin pueda editar una reserva activa. Estados de colores y "Reserva de Americana gris" en vez de "Reserva 3".

    Jordi: catálogo en tarjetas con foto. Arreglar o quitar los desplegables de talla, que salen vacíos. "Volver a la donación" da 404. Reservas del detalle de prenda solo para el admin.

    César: fotos en todas las prendas (ojo, .gitignore excluye su carpeta), imagen por defecto y que no se borre al editar. Sedes: "Localizaciones" → "Sedes", título repetido y tildes.

    Entre todos: pie y favicon de CorporaDress; quitad de la home y del README las devoluciones si no las hacéis.