using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TodoApp.Data;
using TodoApp.Models;

namespace TodoApp.Services
{
    public class TodoService
    {
        private readonly TodoContext _context;

        public TodoService(TodoContext context)
        {
            _context = context;
        }

        // CREATE
        public async Task<TodoItem> CreateTodoAsync(string title, string? description = null, Priority priority = Priority.Medium)
        {
            var todo = new TodoItem
            {
                Title = title,
                Description = description,
                Priority = priority
            };

            _context.TodoItems.Add(todo);
            await _context.SaveChangesAsync();
            return todo;
        }

        // READ
        public async Task<List<TodoItem>> GetAllTodosAsync()
        {
            return await _context.TodoItems
                .OrderByDescending(t => t.Priority)
                .ThenBy(t => t.CreatedAt)
                .ToListAsync();
        }

        public async Task<TodoItem?> GetTodoByIdAsync(int id)
        {
            return await _context.TodoItems.FindAsync(id);
        }

        public async Task<List<TodoItem>> GetPendingTodosAsync()
        {
            return await _context.TodoItems
                .Where(t => !t.IsCompleted)
                .OrderByDescending(t => t.Priority)
                .ThenBy(t => t.CreatedAt)
                .ToListAsync();
        }

        // UPDATE
        public async Task<bool> UpdateTodoAsync(int id, string? title = null, string? description = null, Priority? priority = null)
        {
            var todo = await _context.TodoItems.FindAsync(id);
            if (todo == null) return false;

            if (title != null) todo.Title = title;
            if (description != null) todo.Description = description;
            if (priority.HasValue) todo.Priority = priority.Value;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> MarkAsCompletedAsync(int id)
        {
            var todo = await _context.TodoItems.FindAsync(id);
            if (todo == null) return false;

            todo.IsCompleted = true;
            todo.CompletedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> MarkAsPendingAsync(int id)
        {
            var todo = await _context.TodoItems.FindAsync(id);
            if (todo == null) return false;

            todo.IsCompleted = false;
            todo.CompletedAt = null;
            await _context.SaveChangesAsync();
            return true;
        }

        // DELETE
        public async Task<bool> DeleteTodoAsync(int id)
        {
            var todo = await _context.TodoItems.FindAsync(id);
            if (todo == null) return false;

            _context.TodoItems.Remove(todo);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}