using JobService.Data;
using Microsoft.EntityFrameworkCore;
using JobService.Services;
using JobService.Services.Interfaces;

public partial class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // ✅ Database (EF Core)
        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(
                builder.Configuration.GetConnectionString("DefaultConnection")));

        // ✅ Controllers
        builder.Services.AddControllers();

        // ✅ Service Layer ONLY (no repository)
        builder.Services.AddScoped<IJobService, JobService.Services.JobServiceImpl>();

        // ✅ Swagger (for testing APIs)
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        var app = builder.Build();

        // ✅ Swagger UI
        app.UseSwagger();
        app.UseSwaggerUI();

        // ✅ Middleware
        app.UseHttpsRedirection();
        app.UseAuthorization();

        // ✅ Test endpoint
        app.MapGet("/", () => "Job Service Running 🚀");

        // ✅ Map controllers
        app.MapControllers();

        app.Run();
    }
}