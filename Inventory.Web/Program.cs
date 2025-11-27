using Inventory.Core.Repositories;
using Inventory.Core.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);

// ------------------------ Add Razor Pages and Blazor ------------------------
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// ------------------------ Configure SQL Connection ------------------------
var connString = builder.Configuration.GetConnectionString("DefaultConnection");

// Register SqlConnection as Scoped for DI
builder.Services.AddScoped(s => new SqlConnection(connString));

// ------------------------ Register Repositories ------------------------
// Repositories without parameters
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<CategoryRepository>();
builder.Services.AddScoped<ProductRepository>();
builder.Services.AddScoped<SupplierRepository>();
builder.Services.AddScoped<CustomerRepository>();

// StockInRepository requires connString + other repositories
builder.Services.AddScoped<StockInRepository>(sp =>
{
    var productRepo = sp.GetRequiredService<ProductRepository>();
    var supplierRepo = sp.GetRequiredService<SupplierRepository>();
    return new StockInRepository(connString, productRepo, supplierRepo);
});

// StockOutRepository only requires SqlConnection
builder.Services.AddScoped<StockOutRepository>(sp =>
{
    var conn = sp.GetRequiredService<SqlConnection>();
    return new StockOutRepository(conn);
});

// ------------------------ Register Services ------------------------
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<SupplierService>();
builder.Services.AddScoped<CustomerService>();
builder.Services.AddScoped<StockInService>();
builder.Services.AddScoped<StockOutService>();

// ------------------------ Authentication & Authorization ------------------------
builder.Services.AddScoped<AuthenticationStateProvider, Inventory.Web.Auth.SessionAuthProvider>();
builder.Services.AddAuthorizationCore();

// ------------------------ Build and Configure App ------------------------
var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseStaticFiles();
app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

// ------------------------ Optional: Test SQL Connection ------------------------
using (var testConn = new SqlConnection(connString))
{
    try
    {
        testConn.Open();
        Console.WriteLine("✅ Connected to SQL Server successfully!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ SQL Connection Failed: {ex.Message}");
    }
}

app.Run();
