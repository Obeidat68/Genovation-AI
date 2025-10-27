# Task Management API

A production-ready .NET 9 Web API for managing tasks and users with role-based access control, built using Clean Architecture and Domain-Driven Design (DDD) principles.

## ✨ Features

### Core Functionality
- **User Management**: Full CRUD operations for users
- **Task Management**: Complete task lifecycle with status tracking
- **Role-Based Access Control (RBAC)**: Admin and User roles with granular permissions
- **JWT Authentication**: Secure token-based authentication
- **API Versioning**: Versioned endpoints (v1)

### Production-Ready Features
- ✅ **JWT Authentication** with Bearer token support
- ✅ **Rate Limiting** to protect against abuse (1000 requests/hour)
- ✅ **Health Checks** for monitoring application status
- ✅ **Memory Caching** for improved performance
- ✅ **Input Validation** using FluentValidation
- ✅ **Comprehensive Logging** with structured logging
- ✅ **OpenAPI/Swagger Documentation** with JWT authentication support

### Architecture
- **Clean Architecture**: Domain, Application, Infrastructure, and Presentation layers
- **Domain-Driven Design (DDD)**: 
  - Value Objects for business invariants (Email, Username, TaskTitle, TaskDescription)
  - Aggregate Roots with private setters and factory methods
  - Domain Events (TaskCreatedEvent, TaskCompletedEvent)
  - Domain Services for complex business logic
- **Repository Pattern** with Unit of Work
- **Dependency Injection** throughout
- **Unit Testing** with XUnit and Moq

## 🚀 Quick Start

### Prerequisites
- .NET 9 SDK or later
- PowerShell or Command Prompt

### Setup

1. **Clone the repository**
   ```bash
   git clone https://github.com/YOUR_USERNAME/Genovation-AI.git
   cd Genovation-AI/GenovationAiTask/GenovationAiTask
   ```

2. **Build the project**
   ```bash
   dotnet build
   ```

3. **Run the application**
   ```bash
   dotnet run
   ```

4. **Access Swagger UI**
   - Open: `http://localhost:5042/swagger`
   - Or: `https://localhost:7293/swagger`

## 📚 API Endpoints

### Authentication
- `POST /api/v1/auth/login` - Authenticate and get JWT token
- `GET /api/v1/auth/me` - Get current user details

### Users (Admin Only)
- `POST /api/v1/users` - Create a new user
- `GET /api/v1/users` - List all users
- `GET /api/v1/users/{id}` - Get user by ID
- `PUT /api/v1/users/{id}` - Update user
- `DELETE /api/v1/users/{id}` - Delete user

### Tasks
- `POST /api/v1/tasks` - Create a task (Admin only)
- `GET /api/v1/tasks` - List all tasks (Admin only) or user's tasks (Users)
- `GET /api/v1/tasks/{id}` - Get task by ID
- `PUT /api/v1/tasks/{id}` - Update task (Admin: all fields, User: status only)
- `DELETE /api/v1/tasks/{id}` - Delete task (Admin only)

### Health Checks
- `GET /health` - Overall health status
- `GET /health/ready` - Readiness check
- `GET /health/live` - Liveness check

## 🔐 Default Users

The database is seeded with:

| Username | Email | Role | Password |
|----------|-------|------|----------|
| admin | admin@example.com | Admin | any |
| john_doe | john.doe@example.com | User | any |

**Note**: Authentication is simplified for demo purposes.

## 🧪 Testing

### Run Unit Tests
```bash
dotnet test
```

### Test with Swagger UI
1. Login with `admin` / `any`
2. Copy the JWT token
3. Click "Authorize" in Swagger UI
4. Enter: `Bearer <your-token>`
5. Test all endpoints

### Test with PowerShell
```powershell
# Login
$login = Invoke-RestMethod -Uri "http://localhost:5042/api/v1/auth/login" `
  -Method Post -ContentType "application/json" -Body '{"username":"admin","password":"any"}'

# Get token
$token = $login.token
$headers = @{ "Authorization" = "Bearer $token" }

# Test endpoint
Invoke-RestMethod -Uri "http://localhost:5042/api/v1/users" -Headers $headers
```

## 📁 Project Structure

```
GenovationAiTask/
├── Controllers/              # API Controllers
│   ├── AuthController.cs
│   ├── UsersController.cs
│   └── TasksController.cs
├── Application/              # Application Layer
│   ├── DTOs/                # Data Transfer Objects
│   ├── Services/            # Application Services
│   ├── Interfaces/          # Service Interfaces
│   └── Validators/          # FluentValidation Rules
├── Domain/                   # Domain Layer
│   ├── Entities/            # Domain Entities
│   ├── ValueObjects/        # Value Objects (DDD)
│   ├── Events/              # Domain Events
│   ├── Services/            # Domain Services
│   └── Enums/               # Domain Enums
├── Infrastructure/           # Infrastructure Layer
│   ├── Persistence/         # EF Core Configuration
│   ├── Repositories/        # Repository Implementations
│   └── Middleware/           # Custom Middleware
├── Tests/                    # Unit Tests
│   ├── Controllers/
│   └── Services/
└── Program.cs                # Application Entry Point
```

## 🎯 Key Technologies

- **.NET 9**: Latest framework version
- **Entity Framework Core**: ORM with in-memory database
- **JWT Bearer Authentication**: Token-based security
- **FluentValidation**: Input validation
- **Swagger/OpenAPI**: API documentation
- **XUnit & Moq**: Unit testing
- **AspNetCoreRateLimit**: Rate limiting
- **Health Checks**: Application monitoring

## 📝 Configuration

Update `appsettings.json` for production:

```json
{
  "JwtSettings": {
    "SecretKey": "your-secret-key-here",
    "ExpirationMinutes": 60
  },
  "IpRateLimiting": {
    "GeneralRules": [
      {
        "Endpoint": "*",
        "Period": "1h",
        "Limit": 1000
      }
    ]
  }
}
```

## 🚀 Deployment

1. Copy `appsettings.Production.example.json` to `appsettings.Production.json`
2. Set your production JWT secret key
3. Configure database connection string (if using SQL Server)
4. Deploy to Azure App Service, Docker, or your preferred hosting

## 📄 License

Created for assessment purposes.

---

**Built with ❤️ using .NET 9, Clean Architecture, and DDD**

