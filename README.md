# Solucionador de Sopa de Letras (Prueba Técnica Full-Stack)

## Descripción

Este proyecto es una aplicación web full-stack diseñada como solución a una prueba técnica. La aplicación permite a los usuarios encontrar palabras ocultas dentro de una sopa de letras (matriz de caracteres), realizando búsquedas en 8 direcciones (horizontal, vertical y diagonales).

La solución está compuesta por:
* Un **Backend** desarrollado como una API RESTful en C# con .NET, que contiene la lógica principal para resolver la sopa de letras.
* Un **Frontend** desarrollado como una Aplicación de Una Sola Página (SPA) en Angular, que proporciona la interfaz de usuario para interactuar con la API.

---

## Tech Stack

| Componente | Tecnologías y Herramientas                                  |
|------------|-----------------------------------------------------------|
| **Backend** | C#, .NET 8, ASP.NET Core Web API                          |
| **Frontend** | Angular 18+, TypeScript, HTML5, CSS3                      |
| **Entorno** | Visual Studio Code, .NET SDK, Node.js, Angular CLI, Git |

---

## Características (Features)

* API robusta para procesar y resolver sopas de letras.
* Interfaz de usuario intuitiva para ingresar la lista de palabras y la matriz.
* Búsqueda de palabras en 8 direcciones distintas.
* Visualización clara e instantánea de los resultados (palabras encontradas y no encontradas).
* Diseño responsivo y limpio.

---

## Guía de Instalación y Ejecución (Getting Started)

A continuación se detallan los pasos para clonar, configurar y ejecutar este proyecto en un entorno local.

### Prerrequisitos

Asegúrate de tener instaladas las siguientes herramientas:
1.  **SDK de .NET 8 (o superior):** [Descargar aquí](https://dotnet.microsoft.com/download)
2.  **Node.js (versión LTS):** [Descargar aquí](https://nodejs.org/)
3.  **Angular CLI (global):** Instalar con `npm install -g @angular/cli`

### Pasos para la Ejecución

El proyecto requiere que tanto el backend como el frontend se ejecuten simultáneamente en dos terminales separadas.

**1. Ejecutar el Backend (API en C#):**
```bash
# 1. Navega a la carpeta del backend
cd Backend

# 2. Restaura las dependencias del proyecto
dotnet restore

# 3. Ejecuta la API
dotnet run --project WordSearch.Api

# El servidor se iniciará y quedará escuchando en una URL como http://localhost:5235


(En una nueva terminal, sin cerrar la anterior)

**2. Ejecutar el Frontend (Angular):**
```bash
# 1. Navega a la carpeta del frontend
cd Frontend/word-search-client

# 2. Instala las dependencias de Node.js
npm install

# 3. Compila y ejecuta la aplicación de Angular
ng serve --open

# Se abrirá automáticamente una pestaña en tu navegador en http://localhost:4200