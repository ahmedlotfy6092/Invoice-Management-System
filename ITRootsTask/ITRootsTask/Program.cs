 
using ITRootsTask;
using ITRootsTask.Helpers;
using ITRootsTask.Models;
using ITRootsTask.Repositories;
using ITRootsTask.Services;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Globalization;
using ITRootsTask.Resources;
using Microsoft.Extensions.Localization;

namespace ITRootsTask
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.Configure<GoogleReCaptchaSettings>(builder.Configuration.GetSection("GoogleReCaptcha"));
            builder.Services.Configure<SmtpSettings>(builder.Configuration.GetSection("Smtp"));
            builder.Services.AddAuthentication("MyCookieAuth")
                      .AddCookie("MyCookieAuth", options =>
                      {
                          options.LoginPath = "/Account/Login";
                          options.AccessDeniedPath = "/Account/Login";
                      });



            builder.Services.AddScoped<GoogleCaptchValidator>();
            builder.Services.AddScoped<EmailSender>();
            builder.Services.AddScoped<IInvoiceRepository, InvoiceRepository>();
            builder.Services.AddScoped<InvoiceService>();
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            //builder.Services.AddScoped<InvoiceService>();
            builder.Services.AddScoped<AccountService>();
            builder.Services.AddHttpContextAccessor(); // مهم جدًا لتسجيل الدخول والخروج
            
            var supportedCultures = new[] { "en", "ar" };

            builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

            builder.Services.Configure<RequestLocalizationOptions>(options =>
            {
                var supportedCultures = new[] { new CultureInfo("en"), new CultureInfo("ar") };

                options.DefaultRequestCulture = new RequestCulture("en");
                options.SupportedCultures = supportedCultures;
                options.SupportedUICultures = supportedCultures;
            });


            builder.Services.AddDbContext<ITRootsDBContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddScoped<IUserRepository, UserRepository>();


            var app = builder.Build();

            app.UseRequestLocalization(app.Services.GetRequiredService<IOptions<RequestLocalizationOptions>>().Value);


            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();


            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            if (app.Environment.IsDevelopment())
            {
                app.UseStaticFiles(new StaticFileOptions
                {
                    OnPrepareResponse = ctx =>
                    {
                        var culture = ctx.Context.Request.Headers["Accept-Language"].ToString();
                        if (culture.StartsWith("ar"))
                        {
                            // Serve RTL version of Bootstrap if available
                            ctx.Context.Response.Headers.Add("Link",
                                "<https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.rtl.min.css>; rel=stylesheet");
                        }
                    }
                });
            }

            app.Run();
        }
    }
}
