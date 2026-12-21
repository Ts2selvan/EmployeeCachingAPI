using EmployeeCachingAPI.Configuration;
using EmployeeCachingAPI.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// Configure database context
builder.Services.AddDatabaseConfiguration(builder.Configuration);
// Configure application services
builder.Services.AddApplicationServices();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
//builder.Services.AddMemoryCache();
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration =
        builder.Configuration["Redis:Configuration"];
    options.InstanceName =
        builder.Configuration["Redis:InstanceName"];
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
app.MapGet("/api/db-check", async (EmployeeDBContext context) =>
{
    var result = await context.Database.CanConnectAsync();

    return result
        ? Results.Ok("Database connected successfully!")
        : Results.Problem("Database connection failed");
});
app.Run();
