# Someren Application

A Windows desktop app for organising a two-day study trip to Someren: the students and lecturers attending, their rooms, the activities and the bar.

Built as a team project by students of Inholland University of Applied Sciences.

**Tech:** C#, Windows Forms, Microsoft SQL Server, Docker

<!-- Add a demo GIF, then remove these comment markers:
![App demo](app.gif)
-->

## Features

- **People and rooms:** view students, lecturers and rooms
- **Activities:** add, edit and remove activities, assign supervisors and participants, and view a weekly timetable
- **Drinks:** manage stock and register sales at the cash register
- **Reports:** revenue for a chosen period and VAT owed per quarter

The code is split into UI, service, data access and model layers.

## Getting started

You need Windows, Visual Studio and Docker Desktop.

1. Rename `.env.example` to `.env` and set `MSSQL_SA_PASSWORD` to a strong password.
2. Rename `SomerenUI/App.config.example` to `SomerenUI/App.config` and use the same password in the connection string.
3. From the folder containing `docker-compose.yml`, start the database:

   ```powershell
   docker compose up -d
   ```

   This creates `someren-database` and fills it using `scaffold-database.sql`.
4. Open the solution in Visual Studio and run `SomerenUI`.

> `.env` and `SomerenUI/App.config` contain credentials, so keep them out of version control.

## Collaborators

- Oleh Dzoba
- Abdullah Ba Abbad
- Solaiman Hossain
- Rienat Zhuravlov
