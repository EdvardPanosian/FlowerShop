using FlowerShop.Api.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("FlowerShopDb")
    ?? throw new InvalidOperationException(
        "Connection string 'FlowerShopDb' was not found.");

builder.Services.AddDbContext<FlowerShopDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services
    .AddIdentityCore<IdentityUser>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<FlowerShopDbContext>()
    .AddSignInManager();

builder.Services
    .AddAuthentication("Bearer")
    .AddBearerToken("Bearer");

builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    await OwnerAccountSeeder.SeedAsync(app.Services, app.Configuration);
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();