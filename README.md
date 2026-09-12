SmartHomes

SmartHomes is an ASP.NET Core MVC web application for browsing, listing, buying, and renting residential properties. The project focuses on building a real-world property marketplace with user authentication, property management, search/filtering, rental workflows, and profile management.

Features

User registration and login using ASP.NET Core Identity

User profile management with profile image upload

Property listing for sale or rent

Property details and featured property display

Property search with location, bedrooms, bathrooms, and area filters

Property image upload with file type and size validation

Rental records with rental period, purpose, price, and status

Property ownership and buyer/tenant status checks

PostgreSQL database integration using Entity Framework Core

Entity Framework Core migrations for database schema management

Authorization for user dashboard features

Tech Stack

Backend: C#, ASP.NET Core MVC

ORM: Entity Framework Core

Database: PostgreSQL

Authentication: ASP.NET Core Identity

Frontend: Razor Views, HTML, CSS, JavaScript, Bootstrap

Development: Visual Studio / .NET CLI

Getting Started

Prerequisites

.NET 10 SDK

PostgreSQL

An IDE such as Visual Studio or VS Code

Setup

Clone the repository.

Create a PostgreSQL database.

Configure the DefaultConnection connection string in your local configuration.

Restore dependencies:

dotnet restore

Apply the Entity Framework Core migrations:

dotnet ef database update

Run the application:

dotnet run

Notes

This is a personal development project built to practice and demonstrate full-stack web development with C#, ASP.NET Core MVC, Entity Framework Core, PostgreSQL, authentication, database relationships, file uploads, and MVC architecture.