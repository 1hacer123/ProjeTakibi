
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.FileProviders;
using ProjeTakipEntity;

var builder = WebApplication.CreateBuilder(args);

// Servis
builder.Services.AddControllers();

// Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/view/html/giris.html"; 
        options.LogoutPath = "/view/html/giris.html"; 
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.Cookie.Name = "ProjeTakipAuth";

        options.Events.OnRedirectToLogin = context =>
        {
            //api çaprısı mı kontrol ve uyarı
            if (context.Request.Path.StartsWithSegments("/api") ||
                context.Request.Headers.Accept.ToString().Contains("application/json"))
            {
                context.Response.StatusCode = 401;
                return Task.CompletedTask;
            }

            context.Response.Redirect(context.Options.LoginPath);
            return Task.CompletedTask;
        };
    });

var app = builder.Build();


app.UseAuthentication();
app.UseAuthorization();
app.MapGet("/", context =>
{
    context.Response.Redirect("/view/html/giris.html");
    return Task.CompletedTask;
});


app.MapGet("/index.html", context =>
{
    context.Response.Redirect("/view/html/giris.html");
    return Task.CompletedTask;
});

app.UseDefaultFiles(new DefaultFilesOptions
{
    DefaultFileNames = new List<string> { "view/html/giris.html" },
    FileProvider = new PhysicalFileProvider(
        Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"))
});

app.UseStaticFiles();
app.MapControllers();
//var entity = new KullaniciEntity();
//entity.EskiSifreleriHashle(); // easki kulanıcıları şifreledik

app.Run();