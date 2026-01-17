# Deployment Guide

This guide explains how to deploy the Simple Todo List application to various platforms.

## 🚀 Local Development

```bash
# Clone the repository
git clone https://github.com/goingmeri/Simple-To-Do-List.git
cd Simple-To-Do-List

# Build and run
dotnet build TodoApp
dotnet run --project TodoApp

# Access at http://localhost:5000
```

## ☁️ Azure App Service

### Prerequisites
- Azure account
- Azure CLI installed

### Steps
1. **Create Azure App Service**
   ```bash
   az webapp create --resource-group myResourceGroup --plan myAppServicePlan --name myTodoApp --runtime "DOTNET|8.0"
   ```

2. **Deploy from GitHub**
   - Go to Azure Portal → App Services → Your App
   - Deployment Center → GitHub
   - Authorize and select your repository
   - Configure build settings for .NET 8

3. **Configure Application Settings**
   - Set `ASPNETCORE_ENVIRONMENT` to `Production`
   - Configure any connection strings if using external database

## 🐳 Docker Deployment

### Create Dockerfile
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["TodoApp/TodoApp.csproj", "TodoApp/"]
RUN dotnet restore "TodoApp/TodoApp.csproj"
COPY . .
WORKDIR "/src/TodoApp"
RUN dotnet build "TodoApp.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "TodoApp.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TodoApp.dll"]
```

### Build and Run
```bash
docker build -t todo-app .
docker run -p 8080:80 todo-app
```

## 🌐 IIS Deployment

### Prerequisites
- Windows Server with IIS
- .NET 8.0 Runtime installed
- ASP.NET Core Hosting Bundle

### Steps
1. **Publish the application**
   ```bash
   dotnet publish TodoApp -c Release -o ./publish
   ```

2. **Copy files to IIS**
   - Copy contents of `./publish` to `C:\inetpub\wwwroot\TodoApp`

3. **Configure IIS**
   - Create new Application Pool (.NET CLR Version: No Managed Code)
   - Create new Website pointing to the application folder
   - Set Application Pool for the website

## 📊 Database Configuration

### For Production
Replace the in-memory database with a persistent solution:

```csharp
// In Program.cs, replace:
builder.Services.AddDbContext<TodoContext>(options =>
    options.UseInMemoryDatabase("TodoAppDB"));

// With SQL Server:
builder.Services.AddDbContext<TodoContext>(options =>
    options.UseSqlServer(connectionString));

// Or PostgreSQL:
builder.Services.AddDbContext<TodoContext>(options =>
    options.UseNpgsql(connectionString));
```

### Environment Variables
- `ConnectionStrings__DefaultConnection` - Database connection string
- `ASPNETCORE_ENVIRONMENT` - Environment (Development/Production)

## 🔒 Security Considerations

- Use HTTPS in production
- Configure proper CORS policies
- Set up authentication if needed
- Use secure connection strings
- Enable request rate limiting

## 📈 Monitoring

- Configure Application Insights (Azure)
- Set up health checks
- Monitor application logs
- Set up alerts for errors

## 🔄 CI/CD Pipeline

Example GitHub Actions workflow:

```yaml
name: Deploy to Azure

on:
  push:
    branches: [ main ]

jobs:
  build-and-deploy:
    runs-on: ubuntu-latest
    steps:
    - uses: actions/checkout@v2
    
    - name: Setup .NET
      uses: actions/setup-dotnet@v1
      with:
        dotnet-version: 8.0.x
        
    - name: Build
      run: dotnet build TodoApp --configuration Release
      
    - name: Publish
      run: dotnet publish TodoApp -c Release -o ./publish
      
    - name: Deploy to Azure
      uses: azure/webapps-deploy@v2
      with:
        app-name: 'your-app-name'
        publish-profile: ${{ secrets.AZURE_WEBAPP_PUBLISH_PROFILE }}
        package: ./publish
```

## 📞 Support

For deployment issues, please:
1. Check the logs for error messages
2. Verify all prerequisites are installed
3. Open an issue on GitHub with deployment details