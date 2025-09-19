
# LogiTrack API – Resumen del Proyecto Final Microsoft Back-End Developer

## 📌 Visión General del Sistema
LogiTrack es una **API Web en ASP.NET Core** diseñada para la **gestión de inventario y órdenes**.  
Integra **Entity Framework Core**, **ASP.NET Identity**, **autenticación JWT** y **caché en memoria** para ofrecer un sistema backend seguro, optimizado y listo para producción.

---

## 🏗️ Arquitectura
- **Framework:** ASP.NET Core 9 Web API
- **Base de Datos:** SQLite con EF Core ORM
- **Autenticación:** ASP.NET Identity + JWT Tokens
- **Autorización:** Acceso basado en roles (`Manager`, `User`)
- **Caché:** Caché en memoria para consultas frecuentes
- **Controladores:**
  - `InventoryController` → CRUD de artículos de inventario
  - `OrderController` → CRUD de órdenes con artículos relacionados
  - `AuthController` → Registro e inicio de sesión de usuarios

---

## 🔑 Funcionalidades Clave
1. **Gestión de Inventario**
   - Agregar, listar y eliminar artículos.
   - Resultados cacheados por **30 segundos** para reducir carga en la base de datos.
   - Ejemplo de respuesta:
     ```json
     { "itemId": 1, "name": "Pallet Jack", "quantity": 12, "location": "Almacén A" }
     ```

2. **Gestión de Órdenes**
   - Crear órdenes con múltiples artículos.
   - Consultar órdenes con **carga ansiosa** (`Include`) para evitar problemas N+1.
   - Ejemplo de resumen: `Orden #1001 para Samir | Artículos: 2 | Fecha: 2025-04-05`

3. **Autenticación y Seguridad**
   - Endpoints de registro e inicio de sesión en `AuthController`.
   - JWT emitido en el login, requerido para todas las rutas protegidas.
   - Acceso basado en roles:
     - `Manager` → Puede agregar/eliminar inventario, gestionar órdenes.
     - `User` → Puede consultar inventario y órdenes.

4. **Optimizaciones de Rendimiento**
   - `.AsNoTracking()` en consultas de solo lectura.
   - Caché en `GET /api/inventory` durante 30s.
   - Reducción de llamadas a la BD centralizando lógica de consultas.

---

## 🧪 Validación del Flujo de Trabajo
✅ **Autenticación**  
- Registrar usuario → `/api/auth/register`  
- Iniciar sesión y obtener JWT → `/api/auth/login`  

✅ **Inventario**  
- Crear artículo (solo Manager) → `/api/inventory [POST]`  
- Listar artículos (con caché) → `/api/inventory [GET]`  
- Eliminar artículo (solo Manager) → `/api/inventory/{id} [DELETE]`  

✅ **Órdenes**  
- Crear orden con artículos → `/api/orders [POST]`  
- Consultar todas las órdenes → `/api/orders [GET]`  
- Consultar orden con artículos → `/api/orders/{id} [GET]`  
- Eliminar orden → `/api/orders/{id} [DELETE]`  

✅ **Pruebas de Seguridad**  
- Sin token → `401 Unauthorized`  
- Usuario sin rol adecuado → `403 Forbidden`  

✅ **Persistencia**  
- El estado de la base de datos sobrevive reinicios del servidor.  

---

## 📖 Conclusión
La **API LogiTrack** es un servicio backend completo, seguro y optimizado, adecuado para escenarios de producción.  
Demuestra **modelado de entidades, autenticación, caché, optimización de consultas y gestión de estado** como parte de un proyecto final de Microsoft Back-End Developer .
