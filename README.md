# Game Backlog Tracker API

A RESTful API built with C# and ASP.NET Core for managing a personal game backlog. Uses Entity Framework Core with SQLite for data persistence.

## Features

- Full CRUD operations for managing games
- SQLite database with EF Core migrations
- Tracks title, platform, genre, release date, status, and rating

## Running

Requires the [.NET SDK](https://dotnet.microsoft.com/download).

```bash
# Restore dependencies
dotnet restore

# Apply database migrations
dotnet ef database update

# Run the server
dotnet run
```

The API will be available at `http://localhost:5000`.

## Endpoints

| Method | Route | Description |
|--------|-------|-------------|
| GET | `/api/game` | Get all games |
| GET | `/api/game/{id}` | Get a game by ID |
| POST | `/api/game` | Add a new game |
| PUT | `/api/game/{id}` | Update a game |
| DELETE | `/api/game/{id}` | Delete a game |

## Example Requests

```bash
# Add a game
curl -X POST http://localhost:5000/api/game -H "Content-Type: application/json" -d "{\"name\":\"Elden Ring\",\"platform\":\"PC\",\"genre\":\"RPG\",\"status\":\"Playing\",\"rating\":9}"

# Get all games
curl -s http://localhost:5000/api/game | python -m json.tool

# Update a game
curl -X PUT http://localhost:5000/api/game/1 -H "Content-Type: application/json" -d "{\"name\":\"Elden Ring\",\"platform\":\"PC\",\"genre\":\"RPG\",\"status\":\"Completed\",\"rating\":10}"

# Delete a game
curl -X DELETE http://localhost:5000/api/game/1
```

## Built With

- C# / ASP.NET Core
- Entity Framework Core
- SQLite"# CSRestAPI" 
