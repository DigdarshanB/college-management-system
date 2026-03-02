var builder = WebApplication.CreateBuilder(args);

// Register MVC controllers
builder.Services.AddControllers();

// Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Swagger UI
app.UseSwagger();
app.UseSwaggerUI();

// Map controller routes
app.MapControllers();

// Optional: root endpoint so "/" doesn't 404
app.MapGet("/", () => "CollegeManagementSystem API is running. Go to /swagger");

app.Run();