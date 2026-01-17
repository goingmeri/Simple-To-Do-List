using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TodoApp.Models;
using TodoApp.Services;

namespace TodoApp.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoApiController : ControllerBase
    {
        private readonly TodoService _todoService;

        public TodoApiController(TodoService todoService)
        {
            _todoService = todoService;
        }

        // GET: api/TodoApi
        [HttpGet]
        public async Task<IActionResult> GetAllTodos()
        {
            var todos = await _todoService.GetAllTodosAsync();
            return Ok(todos);
        }

        // GET: api/TodoApi/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTodo(int id)
        {
            var todo = await _todoService.GetTodoByIdAsync(id);
            if (todo == null)
            {
                return NotFound();
            }
            return Ok(todo);
        }

        // GET: api/TodoApi/pending
        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingTodos()
        {
            var todos = await _todoService.GetPendingTodosAsync();
            return Ok(todos);
        }

        // POST: api/TodoApi
        [HttpPost]
        public async Task<IActionResult> CreateTodo([FromBody] CreateTodoRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var todo = await _todoService.CreateTodoAsync(request.Title, request.Description, request.Priority);
            return CreatedAtAction(nameof(GetTodo), new { id = todo.Id }, todo);
        }

        // PUT: api/TodoApi/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTodo(int id, [FromBody] UpdateTodoRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var success = await _todoService.UpdateTodoAsync(id, request.Title, request.Description, request.Priority);
            if (!success)
            {
                return NotFound();
            }

            var updatedTodo = await _todoService.GetTodoByIdAsync(id);
            return Ok(updatedTodo);
        }

        // PUT: api/TodoApi/5/toggle
        [HttpPut("{id}/toggle")]
        public async Task<IActionResult> ToggleComplete(int id)
        {
            var todo = await _todoService.GetTodoByIdAsync(id);
            if (todo == null)
            {
                return NotFound();
            }

            bool success;
            if (todo.IsCompleted)
            {
                success = await _todoService.MarkAsPendingAsync(id);
            }
            else
            {
                success = await _todoService.MarkAsCompletedAsync(id);
            }

            if (!success)
            {
                return BadRequest("Failed to toggle completion status");
            }

            var updatedTodo = await _todoService.GetTodoByIdAsync(id);
            return Ok(updatedTodo);
        }

        // DELETE: api/TodoApi/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTodo(int id)
        {
            var success = await _todoService.DeleteTodoAsync(id);
            if (!success)
            {
                return NotFound();
            }

            return NoContent();
        }
    }

    public class CreateTodoRequest
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public Priority Priority { get; set; } = Priority.Medium;
    }

    public class UpdateTodoRequest
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public Priority? Priority { get; set; }
    }
}