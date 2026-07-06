using System.Text.Json;

namespace TodolistProject.Models
{
    public class JsonTodoRepository : ITodoRepository
    {
        private readonly string filePath;
        private readonly object lockObject = new();

        public JsonTodoRepository(IWebHostEnvironment environment)
        {
            var dataFolder = Path.Combine(environment.ContentRootPath, "App_Data");
            Directory.CreateDirectory(dataFolder);
            filePath = Path.Combine(dataFolder, "todos.json");
        }

        public IEnumerable<Todo> GetAll(string? searchTerm, string status, string sortBy)
        {
            var todos = ReadTodos();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                todos = todos
                    .Where(todo => todo.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                        || (!string.IsNullOrWhiteSpace(todo.Description)
                            && todo.Description.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)))
                    .ToList();
            }

            todos = status switch
            {
                "completed" => todos.Where(todo => todo.IsCompleted).ToList(),
                "active" => todos.Where(todo => !todo.IsCompleted).ToList(),
                _ => todos
            };

            return sortBy switch
            {
                "title" => todos.OrderBy(todo => todo.Title),
                "oldest" => todos.OrderBy(todo => todo.CreatedAt),
                _ => todos.OrderByDescending(todo => todo.CreatedAt)
            };
        }

        public Todo? GetById(int id)
        {
            return ReadTodos().FirstOrDefault(todo => todo.Id == id);
        }

        public Todo Add(Todo todo)
        {
            var todos = ReadTodos();
            todo.Id = todos.Count == 0 ? 1 : todos.Max(item => item.Id) + 1;
            todo.CreatedAt = DateTime.Now;
            todos.Add(todo);
            WriteTodos(todos);
            return todo;
        }

        public Todo? Update(Todo todo)
        {
            var todos = ReadTodos();
            var existingTodo = todos.FirstOrDefault(item => item.Id == todo.Id);

            if (existingTodo == null)
            {
                return null;
            }

            existingTodo.Title = todo.Title;
            existingTodo.Description = todo.Description;
            existingTodo.IsCompleted = todo.IsCompleted;
            WriteTodos(todos);

            return existingTodo;
        }

        public bool Delete(int id)
        {
            var todos = ReadTodos();
            var todo = todos.FirstOrDefault(item => item.Id == id);

            if (todo == null)
            {
                return false;
            }

            todos.Remove(todo);
            WriteTodos(todos);
            return true;
        }

        public Todo? ToggleStatus(int id)
        {
            var todos = ReadTodos();
            var todo = todos.FirstOrDefault(item => item.Id == id);

            if (todo == null)
            {
                return null;
            }

            todo.IsCompleted = !todo.IsCompleted;
            WriteTodos(todos);
            return todo;
        }

        private List<Todo> ReadTodos()
        {
            lock (lockObject)
            {
                if (!File.Exists(filePath))
                {
                    return new List<Todo>();
                }

                var json = File.ReadAllText(filePath);

                if (string.IsNullOrWhiteSpace(json))
                {
                    return new List<Todo>();
                }

                return JsonSerializer.Deserialize<List<Todo>>(json) ?? new List<Todo>();
            }
        }

        private void WriteTodos(List<Todo> todos)
        {
            lock (lockObject)
            {
                var json = JsonSerializer.Serialize(todos, new JsonSerializerOptions
                {
                    WriteIndented = true
                });

                File.WriteAllText(filePath, json);
            }
        }
    }
}
