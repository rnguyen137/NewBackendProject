using EmployeeAdminPortal.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//4. Add DbContext to the service container and configure it to use SQL Server with the connection string from appsettings.json
builder.Services.AddDbContext<AppDbContext> (options => 
options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//5. Migrate the database using EF Core tools (this step is done in the terminal, not in code):
//    a. Open Nuget Package Manager Console (Tools > NuGet Package Manager > Package Manager Console).
//    b. Run the following commands:
//       - Add-Migration "initial migration" (This creates a migration based on the current model)
//       - Update-Database (This applies the migration to the database, creating the necessary tables)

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

app.Run();
