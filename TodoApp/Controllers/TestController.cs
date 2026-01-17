using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TodoApp.Models;
using TodoApp.Services;

namespace TodoApp.Controllers
{
    public class TestController : Controller
    {
        private readonly TodoService _todoService;

        public TestController(TodoService todoService)
        {
            _todoService = todoService;
        }

        public async Task<IActionResult> Index()
        {
            // Test creating a todo
            try
            {
                var testTodo = await _todoService.CreateTodoAsync("Test Todo", "This is a test", Priority.High);
                ViewBag.Message = $"Successfully created todo with ID: {testTodo.Id}";
                
                // Get all todos
                var todos = await _todoService.GetAllTodosAsync();
                ViewBag.TodoCount = todos.Count;
                
                return View(todos);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error: {ex.Message}";
                return View();
            }
        }
    }
}