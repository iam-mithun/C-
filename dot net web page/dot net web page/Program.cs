using System.Xml.Linq;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var app = builder.Build();

//middleware
app.UseRouting();

app.MapControllerRoute(
        name: "WelcomeRoute",
        pattern: "{controller=Home}/{action=Welcome}/{id?}",
        defaults: new { controller = "Home", action = "Welcome" },
        constraints: new { id = @"\d+" }
    );

app.MapControllerRoute(
        name: default, 
        pattern: "{controller=Home}/{action=Custom}/{name?}"
    );



//app.MapGet("/", () => "Hello World!!");

app.Run();
