# StudyPro

StudyPro is a Blazor web application for college students to organize assignments, due dates, priorities, and progress.

## Team

- Percy Brandot Yarleque Jara
- Evenage Thelma Gorwa
- Dreiser Morales Morales Chacon
- Lawrence Okon

## Current MVP

- Student registration, login, and logout using ASP.NET Core Identity.
- Personal assignment create, read, update, and delete.
- Assignment validation, course/priority/status filters, and owner-only access.
- A course overview derived from the course names on a student's assignments.
- Private study notes with create, edit, and delete actions.
- A study timeline showing overdue and upcoming assignments.
- Dashboard with counts, upcoming work, overdue work, and recently completed work.
- Responsive navigation and StudyPro branding.

The current MVP does not include teacher accounts, independent course administration, chat, or video calls.

## Technology

- .NET 8, C#, ASP.NET Core, Blazor Web App (Interactive Server)
- Entity Framework Core 8 and SQLite
- ASP.NET Core Identity

## Project structure

- src/StudyPro/Components contains the Blazor pages and layouts.
- src/StudyPro/Features contains account, assignment, and note input/services.
- src/StudyPro/Data and src/StudyPro/Migrations contain the EF Core context and schema migrations.
- docs/user-guide.md contains basic instructions for using the application.

## Clone the repository

~~~powershell
git clone https://github.com/egorwa/-study-pro.git
Set-Location -LiteralPath .\-study-pro
~~~

## Run locally

Run these commands from the repository root:

~~~powershell
dotnet restore
dotnet tool restore
dotnet ef database update --project src/StudyPro/StudyPro.csproj --startup-project src/StudyPro/StudyPro.csproj
dotnet build StudyPro.sln
dotnet run --project src/StudyPro/StudyPro.csproj
~~~

Open the address printed by dotnet run. For a plain HTTP local session, select Development explicitly:

~~~powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet run --no-launch-profile --project src/StudyPro/StudyPro.csproj --urls http://localhost:5068
~~~

The application uses ConnectionStrings:DefaultConnection from configuration. Locally, it defaults to Data Source=studypro.db. Keep database files and credentials out of Git.

## Run automated tests

Run the test suite from the repository root:

~~~powershell
dotnet test tests/StudyPro.Tests/StudyPro.Tests.csproj
~~~

## User guide

See [docs/user-guide.md](docs/user-guide.md) for basic instructions on starting and using the application.

## Team links

- [GitHub repository](https://github.com/egorwa/-study-pro)
- [Trello board](https://trello.com/b/qJn8XDnN/study-pro-cse-325-development)

The cloud deployment URL and group demonstration video link should be added here after the team publishes them.

## Development workflow

1. Pull the latest main.
2. Create a branch for the Trello work item.
3. Build the application and manually verify the affected user flows.
4. Push the branch and open a pull request.
5. Have another team member review the pull request before merging.
