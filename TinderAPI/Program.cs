
using Microsoft.EntityFrameworkCore;
using TinderAPI.Models;

namespace TinderAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddAuthorization();

            // important to hide the connection string in appsettings.json
            builder.Services.AddDbContext<CompaniesContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConection")));


            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapGet("/users", async (CompaniesContext db) =>
            {
                return await db.Users.ToListAsync();
            });

            app.Run();
        }
    }
}
