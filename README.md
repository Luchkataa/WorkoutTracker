# WorkoutTracker

**Faculty Number:** 2301321081

##  Project Description

WorkoutTracker is a web application for tracking workouts, built with a RESTful ASP.NET Core Web API and an ASP.NET MVC frontend. The application allows users to create, edit, and view workouts and exercises. It supports features such as search, sorting, pagination, and JWT authentication.

##  Project Structure

- `WorkoutTracker.API/` – ASP.NET Core Web API (backend)
- `WorkoutTracker.Web/` – ASP.NET MVC web client (frontend)

##  Installation and Run Instructions

### 1. Requirements

- .NET 8 SDK
- Visual Studio 2022 or later
- SQL Server (or another compatible database)

### 2. Steps

####  Set Up the Database

1. Open the solution `WorkoutTracker.sln` in Visual Studio.
2. Ensure that the `appsettings.json` file in the `WorkoutTracker.API` project contains the correct connection string for your database.
3. Run the database migrations:

bash
cd WorkoutTracker.API
dotnet ef database update

#### API URL Configuration
The frontend communicates with the backend API via HTTP requests. The API is usually hosted at https://localhost:7296, but this may vary depending on your machine or Visual Studio settings.

If the API runs on a different address (e.g., https://localhost:5001), make sure to update the BaseAddress in the HttpClient configuration accordingly.

####  Run the Application
To run the application, follow these steps:
1. Open the solution `WorkoutTracker.sln` in Visual Studio.
2. Run the 'WorkoutTracker.API' project to start the backend API.
3. Run the 'WorkoutTracker.Web' project to start the frontend web application.
4. You should now be able to access the application, create an account, log in, and start tracking your workouts.