using JN_WEB.Services;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddTransient<SesionExpiradaHandler>();
builder.Services.AddHttpClient(Options.DefaultName).AddHttpMessageHandler<SesionExpiradaHandler>();
builder.Services.AddSession();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseSession();

app.UseExceptionHandler("/Error/CapturarError");

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

// Servir PDFs desde fuera de wwwroot para que no se sobreescriban al publicar
var carpetaPdfs = Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, "..", "Storage", "pdfs"));
Directory.CreateDirectory(carpetaPdfs);
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(carpetaPdfs),
    RequestPath = "/pdfs"
});

app.MapStaticAssets();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Login}/{id?}")
    .WithStaticAssets();

app.Run();
