# EVote - Multi-Company E-Voting System

A multi-company eVoting system built with C#, MySQL, ASP.NET Core MVC, and Clean Architecture.

## Project Structure

```
EVote/
├── src/
│   ├── EVote.Core/          # Domain layer (Entities, Interfaces)
│   ├── EVote.Application/   # Application layer (Services, DTOs)
│   ├── EVote.Infrastructure/# Infrastructure layer (Repositories, DbContext)
│   └── EVote.Web/           # Web layer (Controllers, Views)
```

## Features

- **Multi-Company Support**: Multiple companies can register and manage their own elections
- **Company Management**: Create and manage company profiles
- **Election Management**: Create, publish, and close elections with date ranges
- **Candidate Management**: Add candidates to elections
- **Voting System**: Secure voting with one vote per user per election
- **Results & Winner**: Real-time vote counting and winner calculation
- **Authentication**: User registration and login with role-based access

## Prerequisites

- .NET 10.0 SDK or later
- MySQL 8.0 or later
- Visual Studio 2022 or VS Code

## Setup Instructions

### 1. Install MySQL

Download and install MySQL from [https://dev.mysql.com/downloads/mysql/](https://dev.mysql.com/downloads/mysql/)

### 2. Update Connection String

Edit `src/EVote.Web/appsettings.json` and update the connection string with your MySQL credentials:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=EVoteDb;User=root;Password=YOUR_PASSWORD;SslMode=None;"
  }
}
```

### 3. Create Database and Run Migrations

Open a terminal in the project directory and run:

```bash
# Create the database
dotnet ef database update --project .\src\EVote.Infrastructure\EVote.Infrastructure.csproj --startup-project .\src\EVote.Web\EVote.Web.csproj
```

If you encounter issues with migrations, you can run the SQL scripts manually:

1. Create a new MySQL database:
```sql
CREATE DATABASE EVoteDb CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
```

2. Run the migration SQL from the generated migration files.

### 4. Run the Application

```bash
dotnet run --project .\src\EVote.Web\EVote.Web.csproj
```

The application will be available at `https://localhost:7001` or `http://localhost:5000`

## Default User Roles

After the application runs, you can:
1. Register a new user
2. The first user will need to be assigned admin role manually via database or code
3. Companies can be created via the Companies controller

## API Endpoints

### Companies
- GET /Companies - List all companies
- GET /Companies/Details/{id} - View company details
- POST /Companies/Create - Create new company
- GET /Companies/Edit/{id} - Edit company
- POST /Companies/Edit/{id} - Update company
- GET /Companies/Delete/{id} - Delete company

### Elections
- GET /Elections - List all elections
- GET /Elections/Details/{id} - View election with candidates
- POST /Elections/Create - Create new election
- GET /Elections/Publish/{id} - Publish election
- GET /Elections/Close/{id} - Close election
- GET /Elections/Results/{id} - View election results

### Candidates
- GET /Candidates - List all candidates
- POST /Candidates/Create - Create new candidate
- GET /Candidates/Edit/{id} - Edit candidate
- GET /Candidates/Delete/{id} - Delete candidate

### Voting
- GET /Votes - List available elections to vote
- GET /Votes/Cast/{electionId} - Cast a vote
- GET /Votes/Results/{electionId} - View results

## Technologies Used

- **ASP.NET Core 10** - Web framework
- **Entity Framework Core 9** with Pomelo MySQL provider
- **AutoMapper** - Object mapping
- **FluentValidation** - Input validation
- **Microsoft Identity** - Authentication & Authorization
- **MySQL** - Database

## Contributing

1. Fork the repository
2. Create a feature branch
3. Commit your changes
4. Push to the branch
5. Create a Pull Request

## License

MIT License
