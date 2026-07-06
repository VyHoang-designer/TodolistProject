using Microsoft.AspNetCore.Mvc;
using TodolistProject.Models;

namespace TodolistProject.Controllers
{
    public class TodosController : Controller
    {
        private readonly ITodoRepository todoRepository;

        public TodosController(ITodoRepository todoRepository)
        {
            this.todoRepository = todoRepository;
        }

        public IActionResult Index(string? searchTerm, string status = "all", string sortBy = "newest")
        {
            var model = new TodoFilterViewModel
            {
                Todos = todoRepository.GetAll(searchTerm, status, sortBy),
                SearchTerm = searchTerm,
                Status = status,
                SortBy = sortBy
            };

            return View(model);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Todo todo)
        {
            if (!ModelState.IsValid)
            {
                return View(todo);
            }

            todoRepository.Add(todo);
            TempData["SuccessMessage"] = "Todo was created successfully.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var todo = todoRepository.GetById(id);

            if (todo == null)
            {
                return NotFound();
            }

            return View(todo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Todo todo)
        {
            if (!ModelState.IsValid)
            {
                return View(todo);
            }

            var updatedTodo = todoRepository.Update(todo);

            if (updatedTodo == null)
            {
                return NotFound();
            }

            TempData["SuccessMessage"] = "Todo was updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            if (!todoRepository.Delete(id))
            {
                return NotFound();
            }

            TempData["SuccessMessage"] = "Todo was deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleStatus(int id)
        {
            if (todoRepository.ToggleStatus(id) == null)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
