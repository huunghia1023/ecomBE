using ecomBE.Application.Interfaces;
using ecomBE.Application.Mappings;
using ecomBE.Application.Services;
using ecomBE.Core.Interfaces;
using ecomBE.Infrastructure.Data;
using ecomBE.Infrastructure.Repositories;
using ecomBE.Infrastructure.Services;
using ecomBE.WebAPI.Filters;
using ecomBE.WebAPI.Middleware;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Serilog;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .CreateLogger();

builder.Host.UseSerilog();

Log.Information("Starting ECommerce Backend Application");

try
{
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

    Log.Information("CORS configured for origins: {@Origins}", portOrigins);

    // Add services to the container.
    // 1. Register the DbContext for Entity Framework Core (EF Core)
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

    Log.Information("Database context registered");

    // 2. Register Repositories
    builder.Services.AddScoped<IProductRepository, ProductRepository>();
    builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
    builder.Services.AddScoped<IProductImageRepository, ProductImageRepository>();

    // 3. Register Services
    builder.Services.AddScoped<IProductService, ProductService>();
    builder.Services.AddScoped<ICategoryService, CategoryService>();
    builder.Services.AddScoped<IProductImageService, ProductImageService>();
    builder.Services.AddScoped<IFileStorageService, LocalFileStorageService>();

    // 4. Register AutoMapper
    builder.Services.AddAutoMapper(typeof(ProductMappingProfile), typeof(ProductImageMappingProfile));

    Log.Information("All services registered successfully");

    // Configure JSON options to handle circular references
    builder.Services.ConfigureHttpJsonOptions(options =>
    {
        options.SerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.SerializerOptions.WriteIndented = true;
    });

    builder.Services.AddControllers()
        .AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
            options.JsonSerializerOptions.WriteIndented = true;
        });

    // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new OpenApiInfo 
        { 
            Title = "ECommerce API", 
            Version = "v1",
            Description = "API for ECommerce Backend with Image Upload Support"
        });
        
        // Add file upload support
        // c.OperationFilter<FileUploadOperationFilter>();
        
        // Include XML comments if available
        var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
        var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
        if (File.Exists(xmlPath))
        {
            c.IncludeXmlComments(xmlPath);
        }
        
        // Add support for file uploads
        c.MapType<IFormFile>(() => new OpenApiSchema
        {
            Type = "string",
            Format = "binary"
        });
    });

    var app = builder.Build();

    app.UseMiddleware<ExceptionHandlingMiddleware>();

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "ECommerce API V1");
            c.RoutePrefix = "swagger"; // Set Swagger UI at /swagger
        });
        Log.Information("Development environment - Swagger enabled at /swagger");
    }

    // Add Serilog request logging
    app.UseSerilogRequestLogging(options =>
    {
        options.MessageTemplate = "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms";
    });

    // Serve static files for uploaded images
    app.UseStaticFiles();

    app.UseHttpsRedirection();
    app.UseHsts();
    app.UseRouting();
    app.UseCors("AllowAngularAppOrigin");
    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllers();

    Log.Information("Application configured and ready to start");
    
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.Information("Shutting down application");
    Log.CloseAndFlush();
}
