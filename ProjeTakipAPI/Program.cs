using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();

var app = builder.Build();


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
});//önce login çıksın diye elklendi 

app.UseStaticFiles();

app.MapControllers();
app.Run();
