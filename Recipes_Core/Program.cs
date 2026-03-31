using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Recipes_Core.Configuration;
using Recipes_Core.Data;
using Recipes_Core.Helpers;
using Recipes_Core.Repositories;
using Recipes_Core.Repositories.Interfaces;
using Recipes_Core.Services;
using System.IO;

var builder = WebApplication.CreateBuilder(args);


builder.Configuration
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

// Bind your custom settings
builder.Services.Configure<AppBehaviorSettings>(
    builder.Configuration.GetSection("")
);

// Retrieve AppBehaviorSettings directly from configuration
var appBehavior = builder.Configuration.Get<AppBehaviorSettings>();

// Bind OrganizationSettings from appsettings.json
builder.Services.Configure<OrganizationSettings>(
    builder.Configuration.GetSection("OrganizationSettings")
);

// Register OrganizationContext as a scoped service
builder.Services.AddScoped<OrganizationContext>();

// Access individual values
bool isLiveSite = appBehavior.IsLive;
bool useMocKLogin = appBehavior.UseMockLogin;
string connectionName = appBehavior.DatabaseConnection;
string connectionString = builder.Configuration.GetConnectionString(connectionName);

// Add services to the container.
builder.Services.AddRazorPages();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));


builder.Services.AddScoped<ThemeService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<EmailService>();
builder.Services.AddScoped<ILoginAttemptRepository, LoginAttemptRepository>();
builder.Services.AddScoped<LoginAttemptAnalyzerService>();
builder.Services.AddHttpContextAccessor();

var orgSettings = builder.Configuration
    .GetSection("OrganizationSettings")
    .Get<OrganizationSettings>();


builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
     .AddCookie(options =>
     {
        {
            options.LoginPath = "/SignIn"; 
            options.AccessDeniedPath = "/AccessDenied";
         }
     }); 

     builder.Services.AddAuthorization();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.ExpireTimeSpan = TimeSpan.FromHours(1);
    options.SlidingExpiration = true;
});

if (isLiveSite)
{
    builder.WebHost.UseKestrel();
}
else
{
    builder.WebHost.UseUrls("http://0.0.0.0:5000");
}
    //Lambda test
    //REMOVE ON LIVE SITE
    //builder.WebHost.UseUrls("http://0.0.0.0:7163");
    

//INTERMEDIATE
//builder.WebHost.UseUrls("http://0.0.0.0:5151");


//LIVE
//builder.WebHost.UseKestrel();
//builder.WebHost.UseUrls("http://0.0.0.0:19034");

//For mobile testing
//

//builder.WebHost.UseKestrel(options =>
//{
//    options.Listen(System.Net.IPAddress.Parse("192.168.1.12"), 5000);
//});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");

    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
//if (useMocKLogin)
//    app.UseMiddleware<MockLoginMiddleware>();
app.UseAuthorization();


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Layout detection middleware goes here
//app.Use(async (context, next) =>
//{

//    //File.AppendAllText("log.txt", $"[{DateTime.Now}] Path: {context.Request.Path}, Cookie present: {context.Request.Cookies.ContainsKey("preferredLayout")}\n");

//    var path = context.Request.Path.Value?.ToLower();
//    var hasCookie = context.Request.Cookies.ContainsKey("preferredLayout");

//    var isDetectionRoute = path.Contains("/detectdevice");
//    var isStaticAsset = path.EndsWith(".js") || path.EndsWith(".css") || path.EndsWith(".png") || path.EndsWith(".jpg");

//    if (path.Contains("/detectdevice"))
//    {
//        await next();
//        return;
//    }

//    if (!hasCookie && !isDetectionRoute && !isStaticAsset)
//    {
//        //File.AppendAllText("log.txt", $"[{DateTime.Now}] Redirecting to /DetectDevice due to missing cookie\n");
//        //context.Response.Redirect("/DetectDevice");
//        context.Response.Redirect($"/DetectDevice?returnUrl={Uri.EscapeDataString(context.Request.Path + context.Request.QueryString)}");
//        return;
//    }

//    // Your layout detection logic...
//    await next();

//});

app.MapRazorPages();

//for mobile testing
app.MapGet("/ping", (HttpContext context) =>
{
    Console.WriteLine($"Ping from: {context.Connection.RemoteIpAddress}");
    return Results.Ok("pong");
});


//File.AppendAllText("log.txt", $"App started at {DateTime.Now}\n");

app.Run();
