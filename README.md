# AcademyCore

A backend Web API for managing an educational academy. It handles courses, lessons, and student registrations.



## Features

- Progress tracking: Tracks what parts of a course the student finished.
- Course structure: Organizes educational content into courses, sections, and lessons.
- Enrollments and reviews: Handles student registrations and course ratings.



## Technologies Used

- C#

- .NET 8 Web API

- Entity Framework Core

- SQL Server



## Swagger UI


<img width="1917" height="1078" alt="image" src="https://github.com/user-attachments/assets/a7fe9bee-445d-4347-a1ec-67f75f685a72" />



## How to Run

1. Clone the project:

   git clone https://github.com/ziyad-aliyo/AcademyCore.git


2. Update the connection string in appsettings.json with your SQL Server credentials.


3. Run migrations:

   dotnet ef database update



4. Run the application:

   dotnet run
