using Microsoft.AspNetCore.Localization;
using OnlineShopWebApp.Repositories;
using Serilog;
using System.Globalization;

namespace OnlineShopWebApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Конфигурация Serilog
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .WriteTo.Console()
                .CreateLogger();

            // Подключение Serilog в качестве службы логирования по умолчанию
            builder.Host.UseSerilog();

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddSingleton<IProductRepository, ProductRepository>();
            builder.Services.AddSingleton<ICartsRepository, CartsRepository>();
            builder.Services.AddSingleton<IOrdersRepository, OrdersRepository>();
            builder.Services.AddSingleton<IFavoritesRepository, FavoritesRepository>();
            builder.Services.AddSingleton<IComparisonRepository, ComparisonRepository>();
            builder.Services.AddSingleton<IRolesRepository, RolesRepository>();

            builder.Services.Configure<RequestLocalizationOptions>(options =>
            {
                var supportedCultures = new[]
                {
                    new CultureInfo("en-US")
                };
                options.DefaultRequestCulture = new RequestCulture("en-US");
                options.SupportedCultures = supportedCultures;
                options.SupportedUICultures = supportedCultures;
            });


            var app = builder.Build();

            app.UseSerilogRequestLogging();

            app.UseHttpsRedirection();

            app.UseRequestLocalization();

            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
