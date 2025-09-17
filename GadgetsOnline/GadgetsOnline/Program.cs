
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Data.Entity.SqlServer;
using System.Data.Entity;

namespace GadgetsOnline
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add connection string from Web.config
            builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
            // Entity Framework 6 connection is configured in web.config or through ConfigureEntityFramework method
            ConfigureEntityFramework();

            // Add services to the container
            builder.Services.AddControllersWithViews(options =>
            {
                options.EnableEndpointRouting = false;
            });

            // Add session services
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(20);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();
            app.UseSession();

            app.MapControllerRoute(
                name: "areas",
                pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            // Register bundles
            RegisterBundles(app);

            app.Run();
        }

        private static void RegisterBundles(WebApplication app)
        {
            // In .NET Core, we typically use bundling and minification through
            // the built-in tag helpers or third-party libraries like WebOptimizer
            // This is a placeholder for the BundleConfig.RegisterBundles functionality
            // You may need to install a package like Smidge or WebOptimizer to replace BundleTable.Bundles
        }

        private static void ConfigureEntityFramework()
        {
            // Configure Entity Framework 6 (not EF Core)
            // This replaces the entityFramework section from web.config
            var instance = System.Data.Entity.SqlServer.SqlProviderServices.Instance;
        }
    }
}
