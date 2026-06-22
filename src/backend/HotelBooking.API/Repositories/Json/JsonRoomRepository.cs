using System.Text.Json;
using HotelBooking.API.Models.Entities;
using HotelBooking.API.Repositories.Interfaces;

namespace HotelBooking.API.Repositories.Json;

public class JsonRoomRepository : IRoomRepository
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _jsonOptions;

    public JsonRoomRepository(IConfiguration configuration, IWebHostEnvironment env)
    {
        var relativePath = configuration["JsonStorage:RoomsFile"] ?? "Data/rooms.json";
        _filePath = Path.Combine(env.ContentRootPath, relativePath);
        _jsonOptions = new JsonSerializerOptions { WriteIndented = true, PropertyNameCaseInsensitive = true };
    }

    private async Task<List<Room>> ReadAsync()
    {
        if (!File.Exists(_filePath))
            return new List<Room>();

        var json = await File.ReadAllTextAsync(_filePath);
        return JsonSerializer.Deserialize<List<Room>>(json, _jsonOptions) ?? new List<Room>();
    }

    private async Task WriteAsync(List<Room> rooms)
    {
        var json = JsonSerializer.Serialize(rooms, _jsonOptions);
        await File.WriteAllTextAsync(_filePath, json);
    }

    public async Task<IEnumerable<Room>> GetAllAsync()
        => await ReadAsync();

    public async Task<IEnumerable<Room>> GetByHotelIdAsync(int hotelId)
    {
        var rooms = await ReadAsync();
        return rooms.Where(r => r.HotelId == hotelId);
    }

    public async Task<Room?> GetByIdAsync(int id)
    {
        var rooms = await ReadAsync();
        return rooms.FirstOrDefault(r => r.RoomId == id);
    }

    public async Task<Room> AddAsync(Room room)
    {
        var rooms = await ReadAsync();
        room.RoomId = rooms.Count > 0 ? rooms.Max(r => r.RoomId) + 1 : 1;
        rooms.Add(room);
        await WriteAsync(rooms);
        return room;
    }

    public async Task<Room?> UpdateAsync(int id, Room room)
    {
        var rooms = await ReadAsync();
        var index = rooms.FindIndex(r => r.RoomId == id);
        if (index < 0) return null;

        room.RoomId = id;
        rooms[index] = room;
        await WriteAsync(rooms);
        return room;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var rooms = await ReadAsync();
        var room = rooms.FirstOrDefault(r => r.RoomId == id);
        if (room is null) return false;

        rooms.Remove(room);
        await WriteAsync(rooms);
        return true;
    }
}
