using Ejemplo2.Models;

namespace Ejemplo2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorPages();
            builder.Services.AddControllersWithViews();
            
            // Add Memory Cache service
            builder.Services.AddMemoryCache();

            // Add HttpClient for API consumption
            builder.Services.AddHttpClient();

            // Configure League of Legends API settings
            builder.Services.Configure<LeagueOfLegendsApiSettings>(builder.Configuration.GetSection("LeagueOfLegendsApi"));
            
            // Register the League of Legends API service
            builder.Services.AddHttpClient<Services.LeagueOfLegendsApiService>(client =>
            {
                client.DefaultRequestHeaders.Add("User-Agent", "Ejemplo2-LoL-App");
            });

            // Keep Star Wars service for backward compatibility (optional)
            builder.Services.AddHttpClient<Services.StarWarsApiService>(client =>
            {
                client.BaseAddress = new Uri("https://swapi.dev/api/");
                client.DefaultRequestHeaders.Add("User-Agent", "Ejemplo2-StarWars-App");
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
            }
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            // Map Razor Pages
            app.MapRazorPages();
            
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
