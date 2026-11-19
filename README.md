# Stadium Guide

A web platform where football fans can discover stadiums, share photos, and review them.

> Status: in development. The domain layer is in place, the rest is planned.

## Features

### Done

- Domain model with stadiums, teams, users, photos and reviews
- Stadiums can have no team or multiple teams, modeled as a many-to-many relationship with primary-stadium and period information
- Value objects for coordinates, ratings and photo metadata
- Reviews linked to a user and a stadium
- Criteria-based review scores (atmosphere, transport, view, facilities)

### Planned

- Application layer with handlers and validation
- Unit tests
- Data layer with EF Core and PostgreSQL
- Web API with pagination and filtering
- One review per user per stadium
- JWT authentication and roles
- Docker Compose and CI
- Simple web or mobile client

## Tech Stack

- C#, .NET
- Planned: EF Core, PostgreSQL, Docker, GitHub Actions

## Project Structure

```
src/
└── StadiumGuide.Domain   # Entities, value objects, base classes
```

More layers will be added as the project grows.

## Author

Eren Keleş
[LinkedIn](https://linkedin.com/in/eren-keles-) · [GitHub](https://github.com/ErenKeles1)