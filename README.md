# Proyecto-final-programacion III

# Sistema de Gestión de Citas (SGDC) - Proyecto Final Programación III

Aplicación web desarrollada en **C# (.NET 10)** con **ASP.NET Core MVC**, **Entity Framework Core (SQLite)** y **Bootstrap 5**, gestionada bajo la metodología **Agile-Scrum** y validada con pruebas automatizadas End-to-End mediante **Microsoft Playwright**.

## Estructura del Repositorio

* **`CitasWeb/`**: Aplicación web principal (Modelos, Controladores, Vistas Razor y base de datos SQLite).
* **`CitasTests/`**: Proyecto de pruebas automatizadas E2E con MSTest y Playwright (`PruebasE2E.cs`).
* **`SistemaGestionCitas.sln`**: Archivo de solución de .NET.

## Funcionalidades del Primer Release (MVP)

* **Seguridad y Control de Acceso:** Inicio y cierre de sesión con manejo de sesiones en servidor (`admin@citas.com` / `123456`).
* **Gestión de Clientes:** Registro, búsqueda por nombre o teléfono y edición, validando que no existan teléfonos duplicados.
* **Catálogo de Servicios:** Creación y eliminación de servicios con validación de precio mayor a cero.
* **Agendamiento de Citas:** Programación en fechas futuras con bloqueo automático de choque de horarios, cambio de estado (*Pendiente*, *Completada*, *Cancelada*) y cálculo de ingresos por rango de fechas.

## Cómo ejecutar el proyecto localmente

1. Clonar el repositorio:
   ```bash
   git clone [https://github.com/eramer39-glitch/Proyecto-final-programacion3.git](https://github.com/eramer39-glitch/Proyecto-final-programacion3.git)
