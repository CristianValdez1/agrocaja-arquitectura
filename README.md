# AgroCaja · Arquitectura en capas

![.NET](https://img.shields.io/badge/.NET_10-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=flat-square&logo=csharp&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL_17-4169E1?style=flat-square&logo=postgresql&logoColor=white)
![EF Core](https://img.shields.io/badge/EF_Core-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![React](https://img.shields.io/badge/React-20232A?style=flat-square&logo=react&logoColor=61DAFB)
![Docker](https://img.shields.io/badge/Docker-2496ED?style=flat-square&logo=docker&logoColor=white)
![xUnit](https://img.shields.io/badge/xUnit-512BD4?style=flat-square)

Módulo de **categorías** de un punto de venta para agrotiendas, hecho **de punta a punta**:
base de datos, backend en capas, seguridad con JWT, pruebas automáticas y frontend en React.

Es una muestra de cómo estructuro mis proyectos. El sistema real del que sale este ejemplo
es privado (tiene datos de un cliente), así que aquí está el mismo patrón aplicado a un solo módulo.

- Demo visual del punto de venta: https://agroventas-demo.netlify.app/
- Portafolio: https://cristianvaldez.netlify.app/

## Qué hace

- Ingreso con usuario y clave. Dos roles: **Admin** (gestiona) y **Cajero** (solo consulta).
- Listar, crear, renombrar y activar/desactivar categorías.
- Nombres únicos sin importar mayúsculas, incluso si dos personas guardan a la vez.
- Bloqueo de la cuenta tras 5 claves incorrectas.

## Arquitectura

```
frontend (React)
     │  HTTP /api
     ▼
AgroCaja.Api ──────────► la puerta: controladores, JWT, códigos HTTP
     │
     ▼
AgroCaja.Negocio ──────► la lógica: servicios + interfaces (contratos)
     │        ▲
     ▼        │ implementa las interfaces
AgroCaja.Dominio      AgroCaja.Datos ──► EF Core + PostgreSQL
(entidades y reglas)

AgroCaja.Intercambio ──► DTOs y ResultadoOperacion (lo que viaja por la Api)
```

| Proyecto | Responsabilidad |
|---|---|
| `AgroCaja.Dominio` | Entidades y sus reglas (`Categoria.Validar()`, bloqueo del `Usuario`). Sin dependencias. |
| `AgroCaja.Intercambio` | DTOs y `ResultadoOperacion<T>`: el formato de entrada y salida. |
| `AgroCaja.Negocio` | Servicios con la lógica y las **interfaces** que necesita (`ICategoriaRepositorio`). No conoce la base de datos. |
| `AgroCaja.Datos` | `AppDbContext`, migraciones y repositorios que **implementan** esas interfaces. |
| `AgroCaja.Api` | Controladores, JWT, permisos e inyección de dependencias (`Program.cs`). |
| `AgroCaja.Pruebas` | Pruebas xUnit de la entidad y de los servicios con repositorios falsos. |

## Decisiones técnicas

- **Inversión de dependencias:** Negocio define las interfaces y Datos las implementa. Se puede cambiar
  de base de datos o probar la lógica sin tocar el resto.
- **Result Pattern:** cada operación devuelve `ResultadoOperacion<T>` (éxito, mensaje, datos, tipo de error).
  La Api lo traduce a 200, 201, 400, 401, 403, 404 o 409 en un solo lugar.
- **Borrado lógico:** las categorías no se borran, se desactivan, para no romper el historial.
- **Nombre único real:** índice único sobre `lower(nombre)` en PostgreSQL. Si dos peticiones chocan,
  el repositorio captura la violación y responde 409 con un mensaje claro, no un error 500.
- **Seguridad:**
  - Toda la Api exige login; lo público se marca con `[AllowAnonymous]`.
  - JWT corto (15 min) en memoria del frontend; token de refresco (7 días) en cookie **HttpOnly** y
    **SameSite=Strict**, guardado en la base solo como hash y rotado en cada uso.
  - Claves con hash PBKDF2 (ASP.NET Core Identity). Mismo mensaje para usuario inexistente y clave mala.
  - Permisos por política: `[Authorize(Policy = "categorias.gestionar")]`.
- **Errores inesperados:** respuesta 500 genérica (ProblemDetails), sin detalles internos.
- **Secretos fuera del código:** cadena de conexión, clave JWT y claves de demo van en `.env` o secretos de usuario.

## Cómo correrlo

### Opción 1: todo con Docker

```bash
cp .env.example .env        # y cambia las claves
docker compose up --build
```

Abre http://localhost:8080 y entra con `admin` / `Admin123!` o `cajero` / `Cajero123!`
(son las claves de `CLAVE_ADMIN` y `CLAVE_CAJERO` en tu `.env`).

### Opción 2: desarrollo

1. Base de datos: `docker compose up db` (queda en `localhost:5435`).
2. Secretos del backend (una sola vez):

   ```bash
   cd backend
   dotnet user-secrets --project AgroCaja.Api set "ConnectionStrings:AgroCaja" "Host=localhost;Port=5435;Database=agrocaja;Username=agrocaja;Password=TU_CLAVE"
   dotnet user-secrets --project AgroCaja.Api set "Jwt:Clave" "una-clave-larga-de-al-menos-32-caracteres"
   dotnet user-secrets --project AgroCaja.Api set "Semilla:ClaveAdmin" "Admin123!"
   dotnet user-secrets --project AgroCaja.Api set "Semilla:ClaveCajero" "Cajero123!"
   dotnet run --project AgroCaja.Api
   ```

   Al arrancar aplica las migraciones y crea los usuarios de demostración.
3. Frontend:

   ```bash
   cd frontend
   npm install
   npm run dev
   ```

   Abre http://localhost:5173 (Vite reenvía `/api` al backend).

## Pruebas

```bash
cd backend
dotnet test
```

15 pruebas: reglas de la entidad (1, 2, 60 y 61 letras), servicio de categorías con un repositorio
en memoria (repetidos, choque al guardar, renombrar sin chocar consigo misma) y autenticación
(permisos por rol, bloqueo tras 5 intentos, rotación del token de refresco).
GitHub Actions las corre en cada push.

## Endpoints

| Método | Ruta | Permiso |
|---|---|---|
| POST | `/api/auth/login` | público |
| POST | `/api/auth/refrescar` | cookie de sesión |
| POST | `/api/auth/salir` | cookie de sesión |
| GET | `/api/categorias` | `categorias.ver` |
| GET | `/api/categorias/{id}` | `categorias.ver` |
| POST | `/api/categorias` | `categorias.gestionar` |
| PUT | `/api/categorias/{id}` | `categorias.gestionar` |
| PATCH | `/api/categorias/{id}/estado` | `categorias.gestionar` |

## Autor

Cristian Valdez · [Portafolio](https://cristianvaldez.netlify.app/) · [GitHub](https://github.com/CristianValdez1)
