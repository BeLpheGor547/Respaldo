# Historia de Usuario: US-001 — Registrar matrícula

## Epic
Gestión de matrículas y alumnos

## Título
Registrar una matrícula para un alumno

## Como
Administrador del sistema

## Quiero
Poder registrar una `Matricula` para un `Alumno` en una `Seccion` y `Año` académico desde la interfaz web (Razor Pages)

## Para
Mantener el historial académico, controlar plazas y generar reportes de inscripciones

---

## Descripción corta
En la página de creación de matrículas (`/Matriculas/Create`) el administrador debe poder seleccionar un alumno existente, elegir año y sección, y crear la matrícula. El sistema debe validar duplicados y disponibilidad de plazas.

---

## Criterios de aceptación (Given / When / Then)

- Dado que estoy autenticado como administrador y accedo a `Matriculas/Create`,  
  Cuando completo el formulario con `AlumnoId`, `SeccionId`, `Año` y envío,  
  Entonces se crea un registro `Matricula` en la base de datos y se redirige a `Matriculas/Details` mostrando los datos creados.

- Dado que intento crear una matrícula con el mismo `AlumnoId` y `Año` ya existente,  
  Cuando envío el formulario,  
  Entonces el sistema muestra un mensaje de validación y no inserta el registro.

- Dado que la `Seccion` seleccionada no tiene plazas disponibles (si aplica negocio),  
  Cuando envío el formulario,  
  Entonces se muestra un error y no se crea la matrícula.

- Dado que los campos obligatorios están vacíos o inválidos,  
  Entonces se muestran mensajes de validación del lado cliente y servidor.

---

## Requisitos funcionales y validaciones
- `AlumnoId` debe existir en la tabla `Alumno`.
- `SeccionId` debe existir en `Secciones`.
- `Año` debe ser un entero entre 2000 y 2100.
- No permitir duplicados por (`AlumnoId`, `Año`).
- Comprobar plazas disponibles en `Secciones` si la entidad tiene capacidad.

---

## Tareas técnicas
- Razor Page: implementar o actualizar `Pages/Matriculas/Create.cshtml` y `Create.cshtml.cs` (Razor Pages).
- ViewModel: usar o crear `MatriculaFormViewModel` para transportar `AlumnoId`, `SeccionId`, `Año`.
- Validaciones: DataAnnotations en ViewModel + comprobaciones en servidor (duplicados, plazas).
- Acceso a datos: usar `AppDbContext` en `Pages/Matriculas/Create.cshtml.cs` (o inyección de un servicio `MatriculaService`).
- UI: reutilizar parcial `_MatriculaFormBodyVM.cshtml` si existe.
- Tests: pruebas unitarias o de integración para creación, validaciones y rechazo de duplicados.
- Migraciones: confirmar `Migrations` si se añaden campos o relaciones.
- Documentación: agregar nota en README sobre cómo crear matrículas y ejecutar migraciones.

---

## Criterios de aceptación técnica / Definition of Done (DoD)
- Código revisado en PR, CI verde.
- Validación cliente y servidor implementada.
- Mensajes de error claros en UI.
- Cobertura de pruebas para reglas críticas (duplicados, plazas).
- Migraciones creadas y comprobadas localmente si se modificó el modelo.
- Documentación breve en la cabecera del controlador/página.

---

## Casos de prueba (breves)
1. Crear matrícula válida → verificar persistencia y redirección.
2. Intentar crear matrícula duplicada → debe fallar con mensaje.
3. Campos vacíos → mostrar validaciones.
4. Sección sin plazas → rechazar creación.

---

## Estimación
3 puntos (tamaño: pequeño-mediano)

## Prioridad
Alta

## Dependencias
- `Alumno` y `Secciones` deben existir y estar pobladas.
- `AppDbContext` configurado con `DefaultConnection` (ver `appsettings.json`).
- Parciales de vista como `_MatriculaFormBodyVM.cshtml` (reutilizar si disponible).

## Notas técnicas específicas para `sisremaPrueba`
- Proyecto Razor Pages / .NET 8: implementar la lógica en `Pages/Matriculas/Create.cshtml.cs` preferentemente, no en MVC controllers.
- Usar `AppDbContext` ya presente en el proyecto.
- Mantener consistencia con `PaginatedList` e infraestructuras existentes para listados y validaciones.