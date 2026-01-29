# AuthApiTest

API REST desarrollada en **ASP.NET Core** que implementa autenticación JWT y un módulo de gestión de incidencias, utilizando **Entity Framework Core** y SQL Server.

Este proyecto sirve como base para sistemas de tickets/incidencias con control de usuarios, categorías, severidad y bitácora.

---

## 🚀 Tecnologías utilizadas

- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- JWT (JSON Web Token)
- Swagger
- Stored Procedures + Triggers
- Autenticación basada en Claims

JWT = JSON Web Token  
DTO = Data Transfer Object  

---

## 📦 Funcionalidades principales

### 🔐 Autenticación

- Login con JWT
- Protección de endpoints mediante `[Authorize]`
- Obtención de usuario desde Claims

---

### 📋 Incidencias

- Crear incidencia
- Listar incidencias
- Obtener incidencia por ID (incluye eliminadas)
- Actualizar estado de incidencia
- Eliminación lógica (estado = Eliminado)
- Bitácora manejada desde base de datos

---