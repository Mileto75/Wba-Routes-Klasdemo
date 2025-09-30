var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

//custom route
app.MapControllerRoute(
    name: "SearchByName",
    pattern:"search/byname/{needle}",
    defaults: new {Controller = "Search", action = "ByName" }
    );
app.MapControllerRoute(
    name: "SearchProductByCategoryAndPrice",
    pattern: "SearchByCatPrice/{id:int}/{price:decimal}",
    defaults: new { Controller = "Products", Action = "SearchByCategoryAndPrice" }
    );
app.MapControllerRoute(
    name: "SearchProductByCategory",
    pattern: "Products/SearchByCategory/{CategoryId:int}",
    defaults: new {Controller = "Products", Action = "SearchByCategory" }
    );
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();
