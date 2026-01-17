# 🌸 Simple Todo List - Pink Theme

A beautiful pink-themed C# web application that demonstrates CRUD operations with ASP.NET Core and Entity Framework Core.

![Todo App](https://img.shields.io/badge/ASP.NET%20Core-8.0-purple)
![Entity Framework](https://img.shields.io/badge/Entity%20Framework-8.0-blue)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5.3-pink)

## ✨ Features

- 🎨 **Beautiful Pink Theme** - Modern gradient design with pink color scheme
- 📝 **Full CRUD Operations** - Create, Read, Update, Delete todos
- 🌐 **Web Interface** - User-friendly responsive web interface
- 🔌 **REST API** - Complete API endpoints with Swagger documentation
- 📊 **Priority System** - High, Medium, Low priority levels
- ✅ **Completion Tracking** - Mark todos as complete/pending
- 🔄 **Real-time Updates** - Instant UI updates after operations

## 🚀 Quick Start

### Prerequisites
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/goingmeri/Simple-To-Do-List.git
   cd Simple-To-Do-List
   ```

2. **Build the application**
   ```bash
   dotnet build TodoApp
   ```

3. **Run the application**
   ```bash
   dotnet run --project TodoApp
   ```

4. **Access the application**
   - Web Interface: `http://localhost:5000`
   - API Documentation: `http://localhost:5000/swagger`

## 📁 Project Structure

```
TodoApp/
├── Controllers/
│   ├── TodoController.cs        # MVC controller for web interface
│   └── Api/TodoApiController.cs # REST API controller
├── Models/
│   └── TodoItem.cs              # Todo entity model
├── Data/
│   └── TodoContext.cs           # Entity Framework DbContext
├── Services/
│   └── TodoService.cs           # Business logic for CRUD operations
├── Views/
│   ├── Shared/_Layout.cshtml    # Main layout with pink theme
│   └── Todo/                    # Todo views (Index, Create, Edit, Delete)
└── Program.cs                   # Application startup and configuration
```

## 🎯 CRUD Operations

### Web Interface
- **CREATE**: Click "Add New Todo" button
- **READ**: View all todos on the main page, or filter by "Pending"
- **UPDATE**: Click edit button on any todo card
- **DELETE**: Click delete button and confirm

### REST API Endpoints
- `GET /api/TodoApi` - Get all todos
- `GET /api/TodoApi/{id}` - Get specific todo
- `GET /api/TodoApi/pending` - Get pending todos
- `POST /api/TodoApi` - Create new todo
- `PUT /api/TodoApi/{id}` - Update todo
- `PUT /api/TodoApi/{id}/toggle` - Toggle completion status
- `DELETE /api/TodoApi/{id}` - Delete todo

## 🎨 Pink Theme Features

- **Gradient Backgrounds** - Beautiful pink gradients throughout
- **Hover Effects** - Smooth animations and transitions
- **Card Design** - Modern card-based layout with shadows
- **Button Styling** - Custom pink-themed buttons
- **Priority Colors** - Pink-based priority indicators
- **Responsive Design** - Works on all screen sizes

## 🛠️ Technologies Used

- **Backend**: ASP.NET Core 8.0
- **Database**: Entity Framework Core with In-Memory Database
- **Frontend**: Bootstrap 5.3.0, Font Awesome 6.0.0
- **API Documentation**: Swagger/OpenAPI
- **Styling**: Custom CSS with pink theme

## 📊 Database Schema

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

## 🤝 Contributing

1. Fork the repository
2. Create your feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🙏 Acknowledgments

- Bootstrap for the responsive framework
- Font Awesome for the beautiful icons
- ASP.NET Core team for the excellent framework

---

⭐ **Star this repository if you found it helpful!**