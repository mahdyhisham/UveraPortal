using DataAccess.Data.Contexts;
using DataAccess.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace UveraPortal.Dev
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var webApplicationBuilder = WebApplication.CreateBuilder(args);


            #region Configuer Services

            webApplicationBuilder.Services.AddControllersWithViews(options =>
            {
                options.Filters.Add( new AutoValidateAntiforgeryTokenAttribute());
            });

            webApplicationBuilder.Services.AddDbContext<PortalDbContext>(options =>
            {
                options.UseSqlServer(webApplicationBuilder.Configuration.GetConnectionString("DefaultConnection"));
            });

            webApplicationBuilder.Services.AddIdentity<PortalUser, IdentityRole>(options =>
            {
                options.Password.RequireNonAlphanumeric=false;
                options.Password.RequireUppercase=false;
                options.Password.RequireLowercase=false;
                options.Password.RequiredLength=6;
                options.User.RequireUniqueEmail=true;
                options.SignIn.RequireConfirmedEmail=false;
                options.SignIn.RequireConfirmedPhoneNumber=false;
                options.SignIn.RequireConfirmedAccount=false;
            }).
            AddEntityFrameworkStores<PortalDbContext>()
            .AddDefaultTokenProviders();

            #endregion


            var app = webApplicationBuilder.Build();


            using var scope = app.Services.CreateScope();

            var services = scope.ServiceProvider;

            var _dbContext = services.GetRequiredService<PortalDbContext>();

            var loggerFactorty = services.GetRequiredService<ILoggerFactory>();

            try
            {
                await _dbContext.Database.MigrateAsync();
            }
            catch (Exception ex)
            {
                var logger = loggerFactorty.CreateLogger<Program>();
                logger.LogError(ex, "An error occurred while migrating the database.");
            }


            #region Kesterl MeddilWares


            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            #endregion



            app.Run();


        }
    }
}
