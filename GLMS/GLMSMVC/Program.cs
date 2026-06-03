using GLMS.MVC.Services.Http;
using GLMS.MVC.Services.TokenService;
using GLMSMVC.Services.Http;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace GLMSMVC
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.WebHost.UseUrls("http://0.0.0.0:8080");

            //core services
            builder.Services.AddHttpContextAccessor();

            builder.Services.AddScoped<ITokenService, TokenService>();
            
            builder.Services.AddTransient<JwtMessageHandler>();
            
            //Session
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession();

            //Cookie authentication
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/ClientAccount/Login";
                    options.LogoutPath = "/ClientAccount/Logout";
                    options.AccessDeniedPath = "/ClientAccount/AccessDenied";

                    options.ExpireTimeSpan = TimeSpan.FromHours(1);
                    options.SlidingExpiration = true;
                });

            builder.Services.AddAuthorization();

            //MVC
            builder.Services.AddControllersWithViews();
            
            //API base URL
            var apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"]
                ?? throw new InvalidOperationException("ApiSettings:BaseUrl is missing");

            Console.WriteLine("API BASE URL = " + apiBaseUrl);
            //HTTP Clients
            builder.Services.AddHttpClient<ClientApiService>(client =>
            {
                client.BaseAddress = new Uri(apiBaseUrl);
            }).AddHttpMessageHandler<JwtMessageHandler>();

            builder.Services.AddHttpClient<ContractApiService>(client =>
            {
                client.BaseAddress = new Uri(apiBaseUrl);
            }).AddHttpMessageHandler<JwtMessageHandler>();

            builder.Services.AddHttpClient<ServiceRequestApiService>(client =>
            {
                client.BaseAddress = new Uri(apiBaseUrl);
            }).AddHttpMessageHandler<JwtMessageHandler>();

            builder.Services.AddHttpClient<AuthApiService>(client =>
            {
                client.BaseAddress = new Uri(apiBaseUrl);
            }).AddHttpMessageHandler<JwtMessageHandler>();

            builder.Services.AddHttpClient<FilesApiService>(client =>
            {
                client.BaseAddress = new Uri(apiBaseUrl);
            }).AddHttpMessageHandler<JwtMessageHandler>();

            //AutoMapper
            builder.Services.AddAutoMapper(cfg =>
            {
                cfg.AddMaps(AppDomain.CurrentDomain.GetAssemblies());
            });

            var app = builder.Build();

            //Error Handling
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            //Pipeline
            app.UseStaticFiles();
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();
            
            app.UseSession();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}