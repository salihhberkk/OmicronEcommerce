# Omicron E-Commerce Product Management API

This project was developed as an e-commerce merchandising management system for managing products and categories.

The main goal of the project is to provide RESTful API endpoints for product CRUD operations, category management, product filtering, and basic business rule validations.

## Technologies

- ASP.NET Core Web API
- Entity Framework Core
- SQL Server LocalDB
- Swagger / OpenAPI
- Layered Architecture
- Domain Driven Design approach

## Project Structure

The solution is separated into four main layers:

- OmicronECommerce.Api
  - Contains controllers, middleware, Swagger configuration and API startup configuration.

- OmicronECommerce.Application
  - Contains DTOs, service interfaces and application services.

- OmicronECommerce.Domain
  - Contains core domain entities and business rules.

- OmicronECommerce.Infrastructure
  - Contains Entity Framework Core DbContext, repositories, configurations and migrations.

## Main Features

### Product Management

The API supports the following product operations:

- Create product
- Get all products
- Get product by id
- Update product
- Delete product
- Make product live
- Make product passive
- Filter products

### Category Management

The API supports the following category operations:

- Create category
- Get all categories
- Get category by id
- Update category
- Delete category

When deleting a category, the API supports the deleteProducts parameter.

If deleteProducts is false and the category has products, the category will not be deleted.

If deleteProducts is true, the category and its related products will be deleted together.

## Business Rules

The following business rules were implemented:

- Product title cannot be null or empty.
- Product title has a maximum length of 200 characters.
- A product can have only one category.
- A product must have a category to be live.
- A product cannot be live if its stock quantity is lower than the category minimum stock quantity.
- Product filtering supports keyword search on title, description and category name.
- Product filtering supports stock quantity range with min and max values.

## API Endpoints

### Products

- POST /api/Products/Create
- GET /api/Products/GetAll
- GET /api/Products/GetProductById
- PUT /api/Products/UpdateProductById
- DELETE /api/Products/DeleteProductById
- PATCH /api/Products/MakeProductLive
- PATCH /api/Products/MakeProductPassive
- GET /api/Products/Filter

### Categories

- POST /api/Categories/Create
- GET /api/Categories/GetAll
- GET /api/Categories/GetById
- PUT /api/Categories/UpdateById
- DELETE /api/Categories/Delete

- The API supports the following category operations:

- Create category

- Get all categories

- Get category by id

- Update category

- Delete category

When deleting a category, the API supports the deleteProducts query parameter.

Example:

```http

DELETE /api/Categories/Delete/{id}?deleteProducts=true

## Database

The project uses SQL Server LocalDB.

Default connection string:

```json
"DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=OmicronECommerceDb;Trusted_Connection=True;TrustServerCertificate=True;"