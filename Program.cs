string EncontrarRaizProjeto()
{
    var diretorio = new DirectoryInfo(AppContext.BaseDirectory);

    while (diretorio != null)
    {
        if (Directory.Exists(
            Path.Combine(diretorio.FullName, "wwwroot")))
        {
            return diretorio.FullName;
        }

        diretorio = diretorio.Parent;
    }

    return Directory.GetCurrentDirectory();
}

var raizProjeto = EncontrarRaizProjeto();


var builder = WebApplication.CreateBuilder(
    new WebApplicationOptions
    {
        Args = args,
        ContentRootPath = raizProjeto,
        WebRootPath = Path.Combine(raizProjeto, "wwwroot")
    }
);


builder.Services.AddControllersWithViews();

var app = builder.Build();


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseRouting();

app.UseStaticFiles();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
