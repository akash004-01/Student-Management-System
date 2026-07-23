# Student Management System

A full-stack CRUD web application built using ASP.NET Core MVC, Entity Framework Core, SQL Server, and Bootstrap. The application allows users to manage student records with Create, Read, Update, and Delete operations.

## Features

* Add new students
* View all students
* Edit student details
* Delete students
* Form validation
* SQL Server database integration
* Responsive Bootstrap UI

## Technologies Used

* ASP.NET Core MVC
* C#
* Entity Framework Core
* SQL Server
* HTML
* CSS
* Bootstrap
* Git & GitHub

## How to Run the Project

1. Clone the repository:

   ```bash
   git clone https://github.com/akash004-01/Student-Management-System.git
   ```

2. Open the project in Visual Studio Code or Visual Studio.

3. Restore the packages:

   ```bash
   dotnet restore
   ```

4. Run the migrations:

   ```bash
   dotnet ef database update
   ```

5. Run the application:

   ```bash
   dotnet run
   ```

6. Open the browser and navigate to:

   ```
   http://localhost:5013
   ```

## Project Structure

* **Models** — Contains the Student model.
* **Views** — Contains Razor views for UI.
* **Controllers** — Contains the HomeController.
* **Data** — Contains ApplicationDbContext.
* **wwwroot** — Contains CSS, JavaScript, and static files.

## Author

**Akash K** — ASP.NET Core MVC Developer
