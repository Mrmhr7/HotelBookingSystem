using System.Text.Json;
using HotelBooking.API.Models.Entities;
using HotelBooking.API.Repositories.Interfaces;

namespace HotelBooking.API.Repositories.Json;

public class JsonHotelRepository : IHotelRepository
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _jsonOptions;

    public JsonHotelRepository(IConfiguration configuration, IWebHostEnvironment env)
    {
        var relativePath = configuration["JsonStorage:HotelsFile"] ?? "Data/hotels.json";
        _filePath = Path.Combine(env.ContentRootPath, relativePath);
        _jsonOptions = new JsonSerializerOptions { WriteIndented = true, PropertyNameCaseInsensitive = true };
    }

    private async Task<List<Hotel>> ReadAsync()
    {
        if (!File.Exists(_filePath))
            return new List<Hotel>();

        var json = await File.ReadAllTextAsync(_filePath);
        return JsonSerializer.Deserialize<List<Hotel>>(json, _jsonOptions) ?? new List<Hotel>();
    }

    private async Task WriteAsync(List<Hotel> hotels)
    {
        var json = JsonSerializer.Serialize(hotels, _jsonOptions);
        await File.WriteAllTextAsync(_filePath, json);
    }

    public async Task<IEnumerable<Hotel>> GetAllAsync()
        => await ReadAsync();

    public async Task<Hotel?> GetByIdAsync(int id)
    {
        var hotels = await ReadAsync();
        return hotels.FirstOrDefault(h => h.HotelId == id);
    }

    public async Task<Hotel> AddAsync(Hotel hotel)
    {
        var hotels = await ReadAsync();
        hotel.HotelId = hotels.Count > 0 ? hotels.Max(h => h.HotelId) + 1 : 1;
        hotels.Add(hotel);
        await WriteAsync(hotels);
        return hotel;
    }

    public async Task<Hotel?> UpdateAsync(int id, Hotel hotel)
    {
        var hotels = await ReadAsync();
        var index = hotels.FindIndex(h => h.HotelId == id);
        if (index < 0) return null;

        hotel.HotelId = id;
        hotels[index] = hotel;
        await WriteAsync(hotels);
        return hotel;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var hotels = await ReadAsync();
        var hotel = hotels.FirstOrDefault(h => h.HotelId == id);
        if (hotel is null) return false;

        hotels.Remove(hotel);
        await WriteAsync(hotels);
        return true;
    }
}
