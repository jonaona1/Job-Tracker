# JobTracker

A web app for keeping track of your job applications in one place. Each user has a private account and can record where they applied, for which role, and how it is going.

I built this project for a .NET course during the 2025/2026 academic year.

![JobTracker job list](screenshot.png)

## Features

- Register, log in and log out
- Add, edit and delete job applications
- Set a status for each one: Applied, Interview, Offer or Rejected
- Filter the list by status
- Open the original job post from the list
- Private data: users can only see and change their own applications
- Form validation for required fields

## Built with

- C# and .NET 8
- ASP.NET Core MVC
- Entity Framework Core 8
- SQLite
- ASP.NET Core Identity for accounts and login
- Bootstrap

## Getting started

You need the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```bash
git clone https://github.com/jonaona1/Job-Tracker.git
cd Job-Tracker/Web.JobTracker
dotnet run
```

Then open http://localhost:5069 in your browser.

You can also open `Web.JobTracker.sln` in Visual Studio 2022 and press F5.

The SQLite database (`jobtracker.db`) is created automatically the first time the app starts, so there is nothing to set up. Register an account to begin. Passwords need at least 6 characters, with an uppercase letter, a lowercase letter, a number and a symbol.

## Project structure

```
Web.JobTracker.sln
Web.JobTracker/
  Areas/Identity/   Login, register and logout pages
  Controllers/      Page requests and job application actions
  Data/             Database context
  Models/           Job application model and status list
  Views/            Razor pages and shared layout
  wwwroot/          CSS, JavaScript and Bootstrap
  Program.cs        App setup
```

## Known limitations

- Password reset emails are not sent, because no email service is configured.
- The database is created without migrations. If the models change, delete `jobtracker.db` and restart the app. This erases the saved data.

## Possible improvements

- Add search and sorting
- Add a dashboard with the number of applications per status
- Use Entity Framework migrations

## Author

Jona Imeri
