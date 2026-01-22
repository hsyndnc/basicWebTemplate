# .NET & Vue.js Web Template

A simple web application template with a .NET 10 Web API Backend and a Vue 3 + Vite Frontend.

## Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org/)

## Project Structure

- `Backend/`: ASP.NET Core Web API
- `Frontend/`: Vue.js + Vite application

## How to Run

### 1. Start the Backend

```bash
cd Backend
dotnet run
```

The API will be available at `http://localhost:5031`.  
Swagger UI: `http://localhost:5031/swagger`

### 2. Start the Frontend

```bash
cd Frontend
npm install  # only first time
npm run dev
```

The Frontend will be available at `http://localhost:5173`.

## Features

- **Backend**:
    - REST API with Controllers
    - Swagger/OpenAPI integration
    - CORS enabled for Frontend access
- **Frontend**:
    - Vue 3 (Composition API)
    - Vue Router
    - Axios for API requests
    - Modern, responsive styling
