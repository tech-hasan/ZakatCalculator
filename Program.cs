// Program.cs
// -----------------------------------------------------------------------------
// This is the ENTRY POINT of the whole application. .NET runs this first.
// In modern ASP.NET Core (since .NET 6) there are no separate Startup classes:
// everything is configured here in one place using the "minimal hosting" model.
// -----------------------------------------------------------------------------

using ZakatCalculator.Services;

// 1) Create the application builder. This reads appsettings.json,
//    environment variables, command-line args, etc.
var builder = WebApplication.CreateBuilder(args);

// Explicitly bind both HTTP and HTTPS URLs during development.
builder.WebHost.UseUrls("https://localhost:7012", "http://localhost:5167");

// 2) REGISTER SERVICES (this is the Dependency Injection container).
//    Anything we register here can be "injected" into controllers automatically.

// Adds support for MVC controllers + Razor views.
builder.Services.AddControllersWithViews();

// Register our own business-logic service.
// "Scoped" = one instance is created per HTTP request, which is the usual
// choice for stateless services like this one.
builder.Services.AddScoped<IZakatCalculatorService, ZakatCalculatorService>();

// 3) Build the app from the configured services.
var app = builder.Build();

// 4) CONFIGURE THE HTTP REQUEST PIPELINE (middleware runs top-to-bottom).
if (!app.Environment.IsDevelopment())
{
    // In production, show a friendly error page instead of a stack trace...
    app.UseExceptionHandler("/Zakat/Error");
    // ...and tell browsers to always use HTTPS for ~30 days.
    app.UseHsts();
}

app.UseHttpsRedirection();   // Redirect http:// requests to https://
app.UseStaticFiles();        // Serve files from wwwroot (css, js, images)

app.UseRouting();            // Match the incoming URL to an endpoint
app.UseAuthorization();      // (Auth is not used here, but kept for good structure)

// 5) DEFINE THE DEFAULT ROUTE.
//    With no URL, the app opens ZakatController -> Index action.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Zakat}/{action=Index}/{id?}");

// 6) Start listening for requests.
app.Run();