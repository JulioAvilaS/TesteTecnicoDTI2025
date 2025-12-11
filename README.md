# Project Documentation Leads (FullStack test)

This document provides a quick guide to the architecture, technological choices, and execution instructions for the lead management project using **Docker Compose**.
The project was developed for technical testing carried out for the company DTI Digital.

---

## 1. Architecture Overview

The project adopts a **three-layer** architecture in containers, where the **Frontend** (Presentation) and **Backend** (Business Logic) are decoupled and orchestrated by Docker Compose. The *Backend* follows the **Clean Architecture** pattern. 

### Technological Choices

The project is built on a three-layer architecture, orchestrated by Docker Compose for the management and initialisation of all services. The Backend (API) is implemented in ASP.NET Core 8, using patterns such as MediatR (simple CQRS) and Entity Framework Core for data access, and is exposed on port 5000. The frontend (SPA) is a React.js application initialised with Vite, which provides the user interface and runs on port 3000. All these services depend on the database, which is SQL Server 2019 (Linux), the main data source, accessible internally through the service name sqlserver_db.


### Directory overview
```bash
/Backend
  /TesteTecnico
    /src
      /TesteTecnico.API
        Program.cs
        Dockerfile
      /TesteTecnico.Application
      /TesteTecnico.Domain
      /TesteTecnico.Infrastructure
      /TesteTecnico.Tests 
  TesteTecnico.sln
      

/Frontend
  /frontend    
    /src (React.js structure)
    Dockerfile

docker-compose.yml
```

## 2. Prerequisites and Installation

### 2.1. Prerequisites

To run the project, you need to have **Docker Desktop** (with Docker Engine and Docker Compose) installed.

### 2.2. Execution (Build & Run)

Navigate to the project root directory (where `docker-compose.yml` is located) and run the command:

```bash
docker compose up --build -d
```

### 2.3 Access

FRONTEND: To find the aplication access http://127.0.0.1:3000

BACKEND: To find the Api access http://localhost:5000. (Swagger interface) http://localhost:5000/swagger/index.html

### 2.4 Environments Variables

The project requires a few environment variables to properly configure communication between services.
All variables are already defined inside the docker-compose.yml, but they are documented here for clarity and for anyone running the project outside Docker.

```bash
ASPNETCORE_ENVIRONMENT: "Development"
DB_CONNECTION: "Server=sqlserver;Database=Leads;User Id=SA;Password=Forte123!;Encrypt=False;TrustServerCertificate=True;Timeout=60"
```