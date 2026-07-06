namespace TodolistProject.Models
{
    public interface ITodoRepository
    {
        IEnumerable<Todo> GetAll(string? searchTerm, string status, string sortBy);
        Todo? GetById(int id);
        Todo Add(Todo todo);
        Todo? Update(Todo todo);
        bool Delete(int id);
        Todo? ToggleStatus(int id);
    }
}
