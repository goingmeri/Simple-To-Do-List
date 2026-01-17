using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TodoApp.Models;
using TodoApp.Services;

namespace TodoApp.Controllers
{
    public class TodoController : Controller
    {
        private readonly TodoService _todoService;

        public TodoController(TodoService todoService)
        {
            _todoService = todoService;
        }

        // GET: Todo
        public async Task<IActionResult> Index()
        {
            var todos = await _todoService.GetAllTodosAsync();
            return View(todos);
        }

        // GET: Todo/Create
        public IActionResult Create()
        {
            return View(new TodoItem());
        }

        // POST: Todo/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TodoItem model)
        {
            // Debug: Log what we received
            Console.WriteLine($"Received Title: '{model.Title}'");
            Console.WriteLine($"Received Description: '{model.Description}'");
            Console.WriteLine($"Received Priority: {model.Priority}");
            Console.WriteLine($"ModelState.IsValid: {ModelState.IsValid}");
            
            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState)
                {
                    Console.WriteLine($"Validation Error - {error.Key}: {string.Join(", ", error.Value.Errors.Select(e => e.ErrorMessage))}");
                }
            }

            if (string.IsNullOrWhiteSpace(model.Title))
            {
                ModelState.AddModelError("Title", "Title is required");
                Console.WriteLine("Title is null or empty");
                return View(model);
            }

            try
            {
                Console.WriteLine("Attempting to create todo...");
                var createdTodo = await _todoService.CreateTodoAsync(model.Title, model.Description, model.Priority);
                Console.WriteLine($"Todo created successfully with ID: {createdTodo.Id}");
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating todo: {ex.Message}");
                ModelState.AddModelError("", $"Error creating todo: {ex.Message}");
                return View(model);
            }
        }

        // GET: Todo/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var todo = await _todoService.GetTodoByIdAsync(id);
            if (todo == null)
            {
                return NotFound();
            }
            return View(todo);
        }

        // POST: Todo/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TodoItem todo)
        {
            if (id != todo.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var success = await _todoService.UpdateTodoAsync(id, todo.Title, todo.Description, todo.Priority);
                if (success)
                {
                    return RedirectToAction(nameof(Index));
                }
                return NotFound();
            }
            return View(todo);
        }

        // POST: Todo/ToggleComplete/5
        [HttpPost]
        public async Task<IActionResult> ToggleComplete(int id)
        {
            Console.WriteLine($"ToggleComplete called with ID: {id}");
            
            var todo = await _todoService.GetTodoByIdAsync(id);
            if (todo == null)
            {
                Console.WriteLine($"Todo with ID {id} not found");
                return NotFound();
            }

            Console.WriteLine($"Todo found: {todo.Title}, IsCompleted: {todo.IsCompleted}");

            if (todo.IsCompleted)
            {
                await _todoService.MarkAsPendingAsync(id);
                Console.WriteLine("Marked as pending");
            }
            else
            {
                await _todoService.MarkAsCompletedAsync(id);
                Console.WriteLine("Marked as completed");
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Todo/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var todo = await _todoService.GetTodoByIdAsync(id);
            if (todo == null)
            {
                return NotFound();
            }
            return View(todo);
        }

        // POST: Todo/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _todoService.DeleteTodoAsync(id);
            return RedirectToAction(nameof(Index));
        }

        // GET: Todo/Pending
        public async Task<IActionResult> Pending()
        {
            var todos = await _todoService.GetPendingTodosAsync();
            return View("Index", todos);
        }
    }
}