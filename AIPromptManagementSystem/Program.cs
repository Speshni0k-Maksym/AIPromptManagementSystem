using AIPromptManagementSystem.Data;
using AIPromptManagementSystem.Middleware;
using AIPromptManagementSystem.Services;
using Azure.Data.Tables;
using Microsoft.EntityFrameworkCore;

namespace AIPromptManagementSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container
            builder.Services.AddControllersWithViews();

            // Database configuration
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // Azure Table Storage configuration
            var azureConnectionString = builder.Configuration["AzureStorage:ConnectionString"];
            if (string.IsNullOrEmpty(azureConnectionString))
            {
                azureConnectionString = builder.Configuration.GetConnectionString("AzureTables");
            }

            if (!string.IsNullOrEmpty(azureConnectionString))
            {
                builder.Services.AddSingleton(x => new TableServiceClient(azureConnectionString));
            }

            // Register services
            builder.Services.AddScoped<IPromptService, PromptService>();
            builder.Services.AddScoped<IAzureTableService, AzureTableService>();

            var app = builder.Build();

            // Configure HTTP request pipeline
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthorization();

            // Custom middleware
            app.UseMiddleware<RequestLoggingMiddleware>();
            app.UseMiddleware<AIUsageMiddleware>();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Prompts}/{action=Index}/{id?}");

            app.Run();
        }
    }
}