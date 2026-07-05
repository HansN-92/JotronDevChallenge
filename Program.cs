using Microsoft.EntityFrameworkCore;
using JotronDevChallenge.Data;

namespace JotronDevChallenge
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddOpenApi();

            // Database
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite("Data Source=certificates.db"));

            // Tillat frontend å snakke med API
            builder.Services.AddCors(options =>
            {
                options.AddDefaultPolicy(policy =>
                    policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
            });

            var app = builder.Build();

            // Opprett database automatisk
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                db.Database.EnsureCreated();
            }

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();
            app.UseCors();
            app.UseStaticFiles(); 
            app.UseAuthorization();
            app.MapControllers();

            // Send index.html som standard
            app.MapFallbackToFile("index.html");

            app.Run();
        }
    }
}