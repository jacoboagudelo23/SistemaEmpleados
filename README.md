# Sistema de Gestión de Empleados
**Autor:** Jacobo Agudelo Bustamante  
**Materia:** Programación Web

---

## 📁 Estructura del Repositorio
```
/
├── EmpleadosMVC/       → Proyecto MVC + CodeFirst
└── EmpleadosAPI/       → Proyecto WebAPI + DatabaseFirst
```

---

## 🚀 Proyecto 1: EmpleadosMVC (Code First)

### Pasos para correr
1. Abrir `EmpleadosMVC` en Visual Studio
2. Verificar cadena de conexión en `appsettings.json`
3. Abrir la **Package Manager Console** y ejecutar:
```powershell
Add-Migration InitialCreate
Update-Database
```
4. Ejecutar el proyecto (`F5`)
5. Ir a: `https://localhost:XXXX/Empleados`

---

## 🚀 Proyecto 2: EmpleadosAPI (Database First)

### Pasos para correr
1. **Primero corra el proyecto MVC** para que la BD `EmpleadosMVC_DB` ya exista
2. Abrir `EmpleadosAPI` en Visual Studio
3. Para generar el contexto con Scaffold desde la BD existente, ejecutar en PMC:
```powershell
Scaffold-DbContext "Server=(localdb)\mssqllocaldb;Database=EmpleadosMVC_DB;Trusted_Connection=True;" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -Force
```
4. O bien usar la BD separada `EmpleadosAPI_DB` definida en `appsettings.json`
5. Ejecutar el proyecto
6. Ir a Swagger: `https://localhost:XXXX/swagger`

### Endpoints disponibles
| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/api/empleados` | Obtener todos |
| GET | `/api/empleados/{id}` | Obtener por ID |
| GET | `/api/empleados/activos` | Solo activos |
| POST | `/api/empleados` | Crear empleado |
| PUT | `/api/empleados/{id}` | Actualizar empleado |
| DELETE | `/api/empleados/{id}` | Eliminar empleado |

---

## 📦 NuGet Packages necesarios (ambos proyectos)
- `Microsoft.EntityFrameworkCore.SqlServer`
- `Microsoft.EntityFrameworkCore.Tools`
- `Microsoft.EntityFrameworkCore.Design`
- (Solo API) `Swashbuckle.AspNetCore`

## 🔧 Requisitos
- Visual Studio 2022
- .NET 8 SDK
- SQL Server LocalDB (viene con Visual Studio)
