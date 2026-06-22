using HotelBooking.API.Data;
using HotelBooking.API.Repositories.Interfaces;
using HotelBooking.API.Repositories.Json;
using HotelBooking.API.Services;
using HotelBooking.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Extensions;

public static class DependencyInjection
{
    /// <summary>
    /// Registers all application services, repositories, and infrastructure.
    /// To switch from JSON to MySQL:
    ///   1. Set "UseMySQL": true in appsettings.json
    ///   2. Provide a valid "ConnectionStrings:DefaultConnection"
    ///   3. Replace JsonHotelRepository/JsonRoomRepository registrations below with
    ///      MySqlHotelRepository/MySqlRoomRepository (see commented lines)
    /// </summary>
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // --- Repositories ---
        // Active: JSON file storage
        services.AddScoped<IHotelRepository, JsonHotelRepository>();
        services.AddScoped<IRoomRepository, JsonRoomRepository>();

        // Switch to MySQL (uncomment after configuring connection string):
        // services.AddScoped<IHotelRepository, MySqlHotelRepository>();
        // services.AddScoped<IRoomRepository, MySqlRoomRepository>();

        // --- Services ---
        services.AddScoped<IHotelService, HotelService>();
        services.AddScoped<IRoomService, RoomService>();
        services.AddScoped<ISearchService, SearchService>();

        // --- EF Core / MySQL (ready for migration) ---
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (!string.IsNullOrWhiteSpace(connectionString))
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseMySql(connectionString,
                    ServerVersion.AutoDetect(connectionString),
                    mysqlOptions => mysqlOptions.EnableRetryOnFailure(3)));
        }
        else
        {
            // Register AppDbContext with an in-memory provider so DI graph resolves
            // even when MySQL is not configured (JSON mode).
            services.AddDbContext<AppDbContext>(options =>
                options.UseInMemoryDatabase("HotelBookingFallback"));
        }

        return services;
    }

    public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new()
            {
                Title = "Hotel Booking API",
                Version = "v1",
                Description = "REST API for managing hotels, rooms, and availability search."
            });

            var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            if (File.Exists(xmlPath))
                c.IncludeXmlComments(xmlPath);
        });

        return services;
    }
}
