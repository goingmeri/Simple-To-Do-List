using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using TodoApp.Data;
using TodoApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddDbContext<TodoContext>(options =>
    options.UseInMemoryDatabase("TodoAppDB"));

builder.Services.AddScoped<TodoService>();
builder.Services.AddControllersWithViews();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Todo}/{action=Index}/{id?}");

app.MapControllers();

// Ensure database is created and seed some sample data
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<TodoContext>();
    var todoService = scope.ServiceProvider.GetRequiredService<TodoService>();
    
    context.Database.EnsureCreated();
    
    // Add some sample todos if database is empty
    if (!context.TodoItems.Any())
    {
        await todoService.CreateTodoAsync("Welcome to Todo App!", "This is a sample todo item", TodoApp.Models.Priority.Medium);
        await todoService.CreateTodoAsync("Try creating a new todo", "Click the 'Add New Todo' button", TodoApp.Models.Priority.High);
    }
}

app.Run();