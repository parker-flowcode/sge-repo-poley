using Container;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddContainer(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

// Los controladores API usan rutas por atributos ([Route], [HttpGet], etc.).
app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Misiones}/{action=MisionesView}/{id?}")
    .WithStaticAssets();

app.Run();