using Microsoft.EntityFrameworkCore;
using QuickResolveAPI.Hubs;
using QuickResolveAPI.Models.Db;
using QuickResolveAPI.Services.Implementation;
using QuickResolveAPI.Services.Interface;
using Scalar.AspNetCore;

namespace QuickResolveAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddAuthorization();
            builder.Services.AddSignalR();
            builder.Services.AddControllers();
            builder.Services.AddOpenApi(options =>
            {
                options.AddDocumentTransformer((document, context, ct) =>
                {
                    document.Info = new()
                    {
                        Title = "QuickResolve API",
                        Version = "v1",
                        Description = "API documentation for QuickResolve"
                    };
                    return Task.CompletedTask;
                });
            });

            builder.Services.AddScoped<IAccountService, AccountService>();
            builder.Services.AddScoped<IChatService, ChatService>();

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.WithOrigins("http://localhost:4200", "http://localhost:3000", "http://localhost:5000", "https://localhost:7000")
                          .AllowAnyMethod()
                          .AllowAnyHeader()
                          .AllowCredentials();
                });
            });

            builder.Services.AddDbContext<QuickResolveDb>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            builder.Services.AddLogging(config =>
            {
                config.AddConsole();
                config.AddDebug();
            });

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();                          // serves /openapi/v1.json
                app.MapScalarApiReference(options =>       // serves /scalar/v1
                {
                    options.Title = "QuickResolve API";
                    options.Theme = ScalarTheme.Default;
                });
                app.MapGet("/", () => Results.Redirect("/scalar/v1"));
            }

            app.UseHttpsRedirection();
            app.UseCors("AllowAll");
            app.UseAuthorization();
            app.MapControllers();
            app.MapHub<ChatHub>("/chatHub");

            app.Run();
        }
    }
}