using InnerPassBank.API.Infrastructure; // Тут живе твій контекст
using Microsoft.EntityFrameworkCore;    // Це для методу UseSqlServer


namespace InnerPassBank.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddDbContext<InnerPassDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // Підключаємо налаштування JSON
            builder.Services.AddControllers()
                .AddJsonOptions(options =>
                {
                    // Ця опція каже: "Якщо бачиш цикл (об'єкт посилається сам на себе) - просто ігноруй його, не ламайся"
                    options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
                });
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


            app.MapControllers();

            app.Run();
        }
    }
}
