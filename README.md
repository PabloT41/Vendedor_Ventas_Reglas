# ComisionesVentas_MVC

Mini-core académico construido con ASP.NET Core MVC. Permite filtrar ventas por rango de fechas y vendedor, aplicar una regla de comisión por monto y mostrar el detalle y los totales.

## Estructura

- `Models`: Vendedor, Venta, Regla y modelos de resultado.
- `Services/CommissionService.cs`: repositorio temporal en memoria y lógica de negocio.
- `Controllers/HomeController.cs`: recibe filtros, valida fechas y prepara la respuesta.
- `Views/Home/Index.cshtml`: formulario y tabla de resultados.
- `database/01_schema_seed.sql`: tablas SQL Server, restricciones, índices y datos de prueba.

## Ejecutar

Requisitos: .NET SDK 10.

```powershell
dotnet run
```

Abrir la URL mostrada por la consola. Si `ConnectionStrings:DefaultConnection` está vacío, la aplicación usa datos semilla en memoria para demostración offline. Si contiene una cadena SQL Server, el mismo servicio consulta `Vendedor`, `Ventas` y `Reglas` mediante EF Core. Ejecutar `database/01_schema_seed.sql` antes de conectar una base persistente.

## Reglas de comisión

- 0 a 999,99: 3 %.
- 1.000 a 4.999,99: 5 %.
- 5.000 o más: 8 %.

## Pruebas manuales

1. Abrir el dashboard.
2. Consultar el rango del 01/12/2026 al 15/12/2026: deben aparecer 6 ventas.
3. Filtrar por Ana López: deben aparecer 2 ventas.
4. Probar una fecha inicial posterior a la fecha final: debe mostrarse un mensaje de validación.
5. Probar un rango sin ventas: debe mostrarse un mensaje informativo.

## MVC y documentación

La documentación oficial recomendada para la exposición es la guía de ASP.NET Core MVC: https://learn.microsoft.com/aspnet/core/mvc/overview

## Contacto

Completar con el nombre, correo y enlaces GitHub del equipo antes de publicar.

## Despliegue en Render

El repositorio incluye `Dockerfile` y `render.yaml`. En Render se debe seleccionar **New > Blueprint**, conectar el repositorio `PabloT41/Vendedor_Ventas_Reglas` y confirmar el servicio `vendedor-ventas-reglas`. La aplicación escucha en el puerto 8080 y utiliza datos semilla si `DefaultConnection` permanece vacío.
