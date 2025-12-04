using ecomBE.Application.Interfaces;
using ecomBE.Application.Mappings;
using ecomBE.Application.Services;
using ecomBE.Core.Interfaces;
using ecomBE.Infrastructure.Data;
using ecomBE.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Read config from appsettings.json
//Log.Logger = new LoggerConfiguration()
//    .ReadFrom.Configuration(builder.Configuration)
//    .Enrich.FromLogContext()
//    .CreateLogger();
//builder.Host.UseSerilog();
// Add services to the container.

var portOrigins = builder.Configuration.GetSection("AppSettings:PortOrigins").Get<string[]>() ?? Array.Empty<string>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularAppOrigin",
        builder =>
        {
            builder.WithOrigins(portOrigins)
                   .AllowAnyMethod()
                   .AllowAnyHeader()
                   .AllowCredentials();
        });
});

// Add services to the container.
// 1. Register the DbContext for Entity Framework Core (EF Core)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Register Repositories
builder.Services.AddScoped<IProductRepository, ProductRepository>();


// 3. Register Services
builder.Services.AddScoped<IProductService, ProductService>();

// 4. Register Filters
//builder.Services.AddScoped<ActionLogFilter>();

// 5. Register Data Seeders
//builder.Services.AddScoped<VulMaToolBE.Infrastructure.Services.UserRightDataSeeder>();

// 6. Register AutoMapper (if needed)
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<ProductMappingProfile>());
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
