# IronForge

A modern Blazor Server application for tracking exercises, logging sets/reps/weight, managing workouts, and supporting a
trainer–trainee system. Built with a N-layer architecture, SQL Server, and integrated with external exercise APIs such
as Wger or API Ninjas.

This app is designed for both personal fitness tracking and professional training workflows.

## Current Database Design (No users yet)

![database-design.png](docs/images/database-design.png)

## Goals with this project

Since I am big into fitness and coding, I think this is the perfect flagship project. I also enjoy using Blazor and
working with APIs.

There will be three user roles as shown below:

- Trainer – Can assign workouts to trainees.
- Trainee – Can pick a trainer, follow assigned workouts, and modify or create their own training plans.
- Admin – Can change roles and add exercises and workouts.

For exercise management:

- Search exercises via external API
- Add custom exercises
- Categorize exercises by muscle groups
- Full CRUD support

For workout planning and logging

- Create workouts (example: push day, pull day, legs, etc.)
- Trainers assign workouts to trainees
- Trainees can log sets, reps, weight
- Scheduled dates, optional notes, and completion status
- Trainees retain full control to modify their workouts even if trainer-assigned

Eventually, I would like to add the following:

- Volume charts
- Muscle group balance
- Weekly/monthly summaries

For the external API integration, I plan to use one of these APIs:

- Wger (structured exercise database)
- API Ninjas (keyword-based search)

## Development Roadmap

### Phase 1 — Application Layer

- Implement services (WorkoutService, ExerciseService, UserService)
- Add external API client abstraction

### Phase 2 — Blazor UI

- Exercise search/import page
- Workout planner
- Workout logger
- Trainer assignment page
- Custom dashboards for each user role

### Phase 3 — Authentication & Roles

- ASP.NET Identity
- Role-based UI and service logic

### Phase 4 — Deployment

- Push to Azure
- Add Key Vault
- Configure SQL connection strings
- Future Enhancements
- Progress analytics
- Messaging between trainer and trainee
- Workout templates

## Tech Stack

- Blazor Server
- ASP.NET Core
- Entity Framework Core
- SQL Server
- N-Layer Architecture
- External Exercise API Integration
- Identity-based Authentication
- Azure App Service + Azure SQL