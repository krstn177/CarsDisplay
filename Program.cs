using CarsDisplay.Models;
using Microsoft.AspNetCore.Builder.Extensions;
using Microsoft.Extensions.Options;
namespace CarsDisplay
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // Bind AppOptions from configuration and register the concrete AppOptions instance.
            builder.Services.Configure<AppOptions>(builder.Configuration.GetSection(AppOptions.ApiParameters));
            builder.Services.AddSingleton(resolver =>
                resolver.GetRequiredService<IOptions<AppOptions>>().Value);

            // Register typed HttpClient for CarsService and validate the configured URL.
            builder.Services.AddHttpClient<Services.CarsService>((serviceProvider, client) =>
            {
                var options = serviceProvider.GetRequiredService<AppOptions>();
                if (!Uri.TryCreate(options.Url, UriKind.Absolute, out var baseUri))
                {
                    throw new InvalidOperationException($"Invalid URL in configuration: '{options.Url ?? "<null>"}'");
                }
                client.BaseAddress = baseUri;
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
