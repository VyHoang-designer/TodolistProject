namespace TodolistProject.Models
{
    public class TodoFilterViewModel
    {
        public IEnumerable<Todo> Todos { get; set; } = new List<Todo>();
        public string? SearchTerm { get; set; }
        public string Status { get; set; } = "all";
        public string SortBy { get; set; } = "newest";
    }
}
