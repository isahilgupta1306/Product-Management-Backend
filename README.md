# 📦 Product Management API

![.NET 8](https://img.shields.io/badge/.NET-8.0-blueviolet?logo=dotnet)
![Build](https://img.shields.io/badge/build-passing-brightgreen)
![Database](https://img.shields.io/badge/Database-MySQL-blue?logo=mysql)
![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)

A complete RESTful API for managing a product catalog, built with modern .NET technologies.  
This project serves as a practical demonstration of building a clean, scalable, and professional backend service.

---

## 🔹 Project Overview

This backend service provides a full suite of CRUD (Create, Read, Update, Delete) operations for a collection of products.  
It's built from the ground up using a modern, decoupled architecture—making it a perfect foundation for any frontend client application (e.g., React, Angular, Blazor).

The project implements **industry best practices**, including:

- Code-First database approach  
- Dependency Injection  
- Asynchronous programming  

---

## 🚀 Tech Stack

| Layer              | Technology              | Purpose                                                     |
|--------------------|-------------------------|-------------------------------------------------------------|
| Platform           | **.NET 8 (LTS)**        | Latest Long-Term Support version of the .NET platform       |
| Web Framework      | **ASP.NET Core Minimal API** | Lightweight, high-performance, boilerplate-free APIs |
| Data Access        | **Entity Framework Core 8** | ORM for database interactions                           |
| Database           | **MySQL**               | Open-source relational database                            |
| Database Tooling   | **MySQL Workbench**     | Schema visualization, management, and running scripts      |
| API Testing        | **Postman / Swagger**   | Testing and documenting API endpoints                      |

---

## ✨ Features

- Full **CRUD Functionality**: Create, Read, Update, Delete products  
- **RESTful API Design**: Clean, intuitive, and standard-compliant endpoints  
- **Persistent Data Storage**: Backed by MySQL  
- **Code-First Database Migrations** with EF Core  
- **Dependency Injection** using ASP.NET Core IoC container  
- **Asynchronous Operations** (`async/await` for performance and scalability)  

---

## 📖 API Endpoints

| Method | Endpoint          | Description                         | Success Response |
|--------|-------------------|-------------------------------------|-----------------|
| GET    | `/products`       | Retrieves all products              | `200 OK`        |
| GET    | `/products/{id}`  | Retrieves a single product by ID    | `200 OK`        |
| POST   | `/products`       | Creates a new product               | `201 Created`   |
| PUT    | `/products/{id}`  | Updates an existing product         | `204 No Content`|
| DELETE | `/products/{id}`  | Deletes a product by ID             | `200 OK`        |

**Example Product JSON**:
```json
{
  "id": 1,
  "name": "Wireless Mechanical Keyboard",
  "price": 129.99
}
