# Project Documentation Leads (FullStack test)

This document provides a quick guide to the architecture, technological choices, and execution instructions for the lead management project using **Docker Compose**.
The project was developed for technical testing carried out for the company DTI Digital.

---

## 1. Visão Geral da Arquitetura

The project adopts a **three-layer** architecture in containers, where the **Frontend** (Presentation) and **Backend** (Business Logic) are decoupled and orchestrated by Docker Compose. The *Backend* follows the **Clean Architecture** pattern. 

### Technological Choices

The project is built on a three-layer architecture, orchestrated by Docker Compose for the management and initialisation of all services. The Backend (API) is implemented in ASP.NET Core 8, using patterns such as MediatR (simple CQRS) and Entity Framework Core for data access, and is exposed on port 5000. The frontend (SPA) is a React.js application initialised with Vite, which provides the user interface and runs on port 3000. All these services depend on the database, which is SQL Server 2019 (Linux), the main data source, accessible internally through the service name sqlserver_db.


## 2. Prerequisites and Installation

### 2.1. Prerequisites

To run the project, you need to have **Docker Desktop** (with Docker Engine and Docker Compose) installed.

### 2.2. Execução (Build & Run)

Navigate to the project root directory (where `docker-compose.yml` is located) and run the command:

```bash
docker compose up --build -d

