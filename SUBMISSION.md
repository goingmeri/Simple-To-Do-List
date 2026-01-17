# C# Todo List Web Application - CRUD Operations Demo

## Project Solution

**Solution File:** `TodoApp.sln`
**Application Type:** ASP.NET Core Web Application with REST API
**Theme:** Beautiful Pink Gradient Design

**Project Structure:**
```
TodoApp/
├── Controllers/
│   ├── TodoController.cs        # MVC web interface
│   └── Api/TodoApiController.cs # REST API endpoints
├── Models/TodoItem.cs           # Entity model with validation
├── Data/TodoContext.cs          # EF Core DbContext
├── Services/TodoService.cs      # Business logic layer
├── Views/                       # Razor views with pink theme
│   ├── Shared/_Layout.cshtml    # Main layout
│   └── Todo/                    # CRUD views
├── Program.cs                   # Startup configuration
└── TodoApp.csproj              # Project dependencies
```

## Database File

**Database:** `todos.db` (SQLite)
- Automatically created on first run
- Contains TodoItems table with full schema
- Includes WAL files for transaction safety

## CRUD Operations Demonstrated

### ✅ CREATE Operations
- **Web Interface:** Beautiful form with pink styling and validation
- **API Endpoint:** `POST /api/TodoApi` with JSON payload
- **Features:** Title, description, priority selection with validation

### ✅ READ Operations  
- **Web Interface:** Card-based display with pink gradients and hover effects
- **API Endpoints:** 
  - `GET /api/TodoApi` - All todos
  - `GET /api/TodoApi/{id}` - Specific todo
  - `GET /api/TodoApi/pending` - Pending todos only

### ✅ UPDATE Operations
- **Web Interface:** Edit form with pre-populated data and pink styling
- **Toggle Complete:** One-click completion toggle with visual feedback
- **API Endpoints:**
  - `PUT /api/TodoApi/{id}` - Update todo details
  - `PUT /api/TodoApi/{id}/toggle` - Toggle completion status

### ✅ DELETE Operations
- **Web Interface:** Confirmation page with pink warning styling
- **API Endpoint:** `DELETE /api/TodoApi/{id}` - Permanent deletion
- **Safety:** Confirmation dialog prevents accidental deletion

## How to Run

1. **Build:** `dotnet build TodoApp`
2. **Run:** `dotnet run --project TodoApp`
3. **Access:** 
   - Web App: `https://localhost:5001`
   - API Docs: `https://localhost:5001/swagger`

## Key Features

### Backend Architecture
- **ASP.NET Core 8.0** web framework
- **Entity Framework Core** with SQLite
- **Dependency Injection** for services
- **REST API** with Swagger documentation
- **MVC Pattern** for web interface

### Frontend Design
- **Pink Gradient Theme** throughout the application
- **Responsive Bootstrap 5** layout
- **Font Awesome Icons** for visual appeal
- **Smooth Animations** and hover effects
- **Card-based Design** for modern look

### Technical Features
- **Data Validation** and error handling
- **Async/await** patterns throughout
- **Anti-forgery Tokens** for security
- **Priority System** with visual indicators
- **Timestamp Tracking** for creation and completion
- **API Documentation** with Swagger UI

## Database Schema

```sql
TodoItems (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Title NVARCHAR(200) NOT NULL,
    Description NVARCHAR(500),
    IsCompleted BOOLEAN DEFAULT 0,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    CompletedAt DATETIME,
    Priority INTEGER NOT NULL
)
```

## Button Functionality Verified

All buttons are properly implemented and functional:
- ✅ **Add New Todo** - Creates new todos
- ✅ **Edit** - Opens edit form with current data
- ✅ **Delete** - Shows confirmation page
- ✅ **Mark Complete/Pending** - Toggles completion status
- ✅ **Save Changes** - Updates todo with validation
- ✅ **Cancel/Back** - Returns to main list

The application successfully demonstrates all four CRUD operations with a beautiful pink-themed web interface, complete REST API, and proper backend architecture.