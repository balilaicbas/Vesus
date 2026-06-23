# Vesus — Chess Events Platform

An ASP.NET Core MVC web application inspired by [vesus.org](https://www.vesus.org), a free platform for managing and publishing chess tournaments.

## Features

- **Event discovery** — browse tournaments with filters by status, time control and country
- **Tournament detail** — info, registered players, pairings and live standings in tabbed view
- **Online registration** — pre-register for open tournaments directly from the browser
- **Players directory** — searchable list of players with FIDE ratings and titles
- **FIDE compliant** — standings with Buchholz, Buchholz Cut-1 and Sonneborn-Berger tie-breaks

## Pages

| Route | Description |
|---|---|
| `/` | Home — hero, upcoming events, platform features |
| `/Tournaments` | Tournament list with search and filters |
| `/Tournaments/Details/{id}` | Tournament detail (Info / Players / Pairings / Standings) |
| `/Tournaments/Register/{id}` | Online registration form |
| `/Players` | Player directory |

## Tech Stack

- **ASP.NET Core 10 MVC**
- **Razor Views** with tag helpers
- **Vanilla CSS** (no external frameworks)
- **C# in-memory data** via `TournamentService` (no database required to run)

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

### Run locally

```bash
git clone https://github.com/balilaicbas/Vesus.git
cd Vesus
dotnet run
```

The app will start at `http://localhost:5000` (or the port shown in the terminal).

## Project Structure

```
Vesus/
├── Controllers/
│   ├── HomeController.cs
│   ├── TournamentsController.cs
│   └── PlayersController.cs
├── Models/
│   ├── Tournament.cs
│   ├── Player.cs
│   ├── Standing.cs
│   ├── Round.cs
│   └── Registration.cs
├── Services/
│   └── TournamentService.cs   ← sample data
├── Views/
│   ├── Home/
│   ├── Tournaments/
│   ├── Players/
│   └── Shared/_Layout.cshtml
└── wwwroot/
    ├── css/site.css
    └── js/site.js
```

## License

MIT
