using AmrozeWebApp;
using AmrozeWebApp.CheckCif;
using AmrozeWebApp.DAO;
using AmrozeWebApp.IpAddressHelper;
using AmrozeWebApp.Models;
using AmrozeWebApp.Services;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Http;
using Mvc.RoleAuthorization.Data;
using Serilog;
using System.Diagnostics;
using System.Globalization;
using System.Net.Http.Headers;

var builder = WebApplication.CreateBuilder(args);




//cif
builder.Services.Configure<HttpClientFactoryOptions>(
    nameof(AccountService), opts =>
    {
        opts.HttpClientActions.Add(client =>
        {
            client.BaseAddress = new Uri("http://10.64.216.4:7902/");
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
        });
    });

builder.Services.AddHttpClient<IAccountService, AccountService>(nameof(AccountService));







Log.Logger = new LoggerConfiguration()
	.WriteTo.File("logs/AmrozeWebApp.txt", rollingInterval: RollingInterval.Day) // Log file will be created in "logs" folder
	.CreateLogger();

// Add Serilog to the logging pipeline
builder.Host.UseSerilog();  // Replace default logger with Serilog

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<LoginIpCaptureFilter>(); // ? filter yahan hona chahiye
});


// Add framework services.
builder.Services
	.AddControllersWithViews();
builder.Services.AddSingleton<ApplicationDataService>();
builder.Services.AddScoped<IVerifaliaApiCheck, VerifaliaApiCheck>();
builder.Services.AddScoped<IIpInfoService, IpInfoService>();
builder.Services.AddMvc().AddJsonOptions(options => options.JsonSerializerOptions.PropertyNamingPolicy = null);
// Add Kendo UI services to the services container
builder.Services.AddKendo();
builder.Services.AddHttpContextAccessor(); // Register IHttpContextAccessor
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
	options.IdleTimeout = TimeSpan.FromMinutes(60); // Set session timeout
	//options.IdleTimeout = TimeSpan.FromSeconds(15);
	options.Cookie.HttpOnly = true;
	options.Cookie.IsEssential = true;
});





//builder.Services.AddSingleton<AmrozeWebApp.Controllers.LoginModelController>(); // Register your service
//builder.Services.AddSingleton<AmrozeWebApp.Controllers.LoginModelController>(); // Register your service

// Add framework services.


// Add services to the container.


builder.Services.AddDbContext<ApplicationDbContext>(options =>
	options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
	var supportedCultures = new[] { new CultureInfo("en-GB") }; // or your preferred culture
	options.DefaultRequestCulture = new RequestCulture("en-GB");
	options.SupportedCultures = supportedCultures;
	options.SupportedUICultures = supportedCultures;
});



var app = builder.Build();

// In Program.cs (or Startup.Configure for older .NET versions)

app.MapGet("/CIf", async (string CNIC) =>
{
    // Optional: simulate a small delay to look realistic
    await Task.Delay(TimeSpan.FromMilliseconds(200));

    // Stub logic – change/extend as you like
    if (CNIC == "1710281327445")
    {
        return Results.Json(new[]
        {
            new
            {
                Result = "00^Account Exists",
                CIFNO  = "1"
            }
        });
    }

    // Anything else ? not found
    return Results.Json(Array.Empty<object>());
});

//builder.Services.ConfigureApplicationCookie(options =>
//{
//	options.Cookie.Name = ".AspNetCore.Mvc.CookieTempDataProvider";
//	options.ExpireTimeSpan = TimeSpan.FromSeconds(40);
//	options.SlidingExpiration = true;	

//});
app.UseRequestLocalization();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Home/Error");
	// The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
	app.UseHsts();
}





app.UseHttpsRedirection();
app.UseStaticFiles();

var options = new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor |
                       ForwardedHeaders.XForwardedProto |
                       ForwardedHeaders.XForwardedHost
};

options.KnownNetworks.Clear();
options.KnownProxies.Clear();

app.UseForwardedHeaders(options);

app.UseRouting();

app.UseAuthentication();  // Add this before UseAuthorization
app.UseAuthorization();

var logger = app.Services.GetRequiredService<ILogger<Program>>();
logger.LogInformation("Application started.");

app.UseSession();
//app.MapControllerRoute(
//		name: "areaRoute",
//		pattern: "{area:exists}/{controller}/{action}",
//		defaults: new { action = "Index" });


app.MapControllerRoute(
	name: "default",
	pattern: "{controller=LoginModel}/{action=Login}/{id?}");

app.Run();
