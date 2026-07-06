# Todo List Management

This is an ASP.NET Core MVC Todo List application for an Intern Developer test.

## Features

- View all todos
- Create a new todo
- Edit an existing todo
- Delete a todo
- Mark a todo as completed or active
- Search by title or description
- Filter by status: all, active, completed
- Sort by newest, oldest, or title
- Responsive Bootstrap UI
- Server-side validation
- JSON file persistence

## Technologies

- ASP.NET Core MVC
- C#
- Razor Views
- Bootstrap
- JSON file storage
- Repository Pattern
- Dependency Injection
- Docker

## Project Structure

```text
Controllers/
  TodosController.cs

Models/
  Todo.cs
  TodoFilterViewModel.cs
  ITodoRepository.cs
  JsonTodoRepository.cs

Views/
  Todos/
    Index.cshtml
    Create.cshtml
    Edit.cshtml

wwwroot/
  css/site.css
```

## How To Run

1. Open a terminal in the project folder.

```bash
cd TodolistProject
```

2. Restore dependencies.

```bash
dotnet restore
```

3. Run the application.

```bash
dotnet run
```

4. Open the URL shown in the terminal, usually:

```text
https://localhost:xxxx
```

## Run With Docker

1. Build the Docker image.

```bash
docker build -t todolist-project .
```

2. Run the container.

```bash
docker run --name todolist-project -p 8080:8080 todolist-project
```

3. Open the application.

```text
http://localhost:8080/Todos
```

To keep todo data after the container is removed, mount a local folder:

```bash
docker run --name todolist-project -p 8080:8080 -v "%cd%/App_Data:/app/App_Data" todolist-project
```

Or run with Docker Compose:

```bash
docker compose up --build
```

## Data Storage

Todos are stored in:

```text
App_Data/todos.json
```

The file is created automatically when the first todo is saved.

## Notes

This project uses a repository layer to separate data access from the controller. The controller receives `ITodoRepository` through Dependency Injection, making the code easier to maintain and extend.
