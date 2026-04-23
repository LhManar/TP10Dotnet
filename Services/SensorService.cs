using DashboardData.Data;
using DashboardData.Models;
using Microsoft.EntityFrameworkCore;

namespace DashboardData.Services;

public class SensorService : ISensorService
{
    private readonly AppDbContext _context;

    public SensorService(AppDbContext context)
    {
        _context = context;
    }

    // --- LECTURE ---

    public async Task<List<SensorData>> GetSensorsAsync() => 
        await _context.Sensors.Include(s => s.Location).ToListAsync();

    public async Task<List<Location>> GetLocationsAsync() => 
        await _context.Locations.ToListAsync();

    public async Task<SensorData?> GetSensorByIdAsync(int id) => 
        await _context.Sensors.Include(s => s.Location).Include(s => s.Values).FirstOrDefaultAsync(s => s.Id == id);

    // --- ACTIONS ÉCRITURE ---

    public async Task AddSensorAsync(SensorData sensor)
    {
        sensor.LastUpdate = DateTime.Now;
        sensor.Values ??= new List<SensorValueHistory>();
        sensor.Values.Add(new SensorValueHistory { Value = sensor.Value, Timestamp = DateTime.Now });
        _context.Sensors.Add(sensor);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateSensorAsync(SensorData sensor)
    {
        sensor.LastUpdate = DateTime.Now;
        _context.SensorValueHistories.Add(new SensorValueHistory 
        { 
            Value = sensor.Value, 
            Timestamp = DateTime.Now, 
            SensorDataId = sensor.Id 
        });
        _context.Update(sensor);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteSensorAsync(int id)
    {
        var sensor = await _context.Sensors.FindAsync(id);
        if (sensor != null) 
        { 
            _context.Sensors.Remove(sensor); 
            await _context.SaveChangesAsync(); 
        }
    }

    // AJOUT : Implémentation de AddLocationAsync (Correction Erreur CS0535)
    public async Task AddLocationAsync(Location location)
    {
        _context.Locations.Add(location);
        await _context.SaveChangesAsync();
    }

    // --- STATISTIQUES ---

    public async Task<int> GetTotalCountAsync() => await _context.Sensors.CountAsync();

    public async Task<double> GetAverageValueAsync() => 
        await _context.Sensors.AnyAsync() ? await _context.Sensors.AverageAsync(s => s.Value) : 0;

    public async Task<double> GetMaxValueAsync() => 
        await _context.Sensors.AnyAsync() ? await _context.Sensors.MaxAsync(s => s.Value) : 0;

    // AJOUT : Implémentation de GetCriticalSensorsAsync (Correction Erreur CS0535)
    public async Task<List<SensorData>> GetCriticalSensorsAsync(double threshold)
    {
        return await _context.Sensors
            .Include(s => s.Location)
            .Where(s => s.Value > threshold)
            .OrderByDescending(s => s.Value)
            .ToListAsync();
    }

    public async Task<List<LocationStat>> GetAverageValueByLocationAsync()
    {
        return await _context.Sensors
            .GroupBy(s => s.Location != null ? s.Location.Name : "Inconnu")
            .Select(g => new LocationStat 
            { 
                LocationName = g.Key ?? "Inconnu", 
                AverageValue = g.Average(s => s.Value) 
            })
            .ToListAsync();
    }

    public async Task<List<LocationCountStat>> GetSensorCountByLocationAsync()
    {
        return await _context.Sensors
            .GroupBy(s => s.Location != null ? s.Location.Name : "Inconnu")
            .Select(g => new LocationCountStat 
            { 
                LocationName = g.Key ?? "Inconnu", 
                Count = g.Count() 
            })
            .ToListAsync();
    }

    // --- RECHERCHE ET FILTRES ---

    public async Task<List<SensorData>> SearchSensorsAsync(string? location, string? text, bool criticalOnly)
    {
        var query = _context.Sensors.Include(s => s.Location).AsQueryable();

        if (!string.IsNullOrEmpty(location))
        {
            query = query.Where(s => s.Location != null && s.Location.Name == location);
        }

        if (!string.IsNullOrEmpty(text))
        {
            query = query.Where(s => s.Name.Contains(text));
        }

        if (criticalOnly)
        {
            query = query.Where(s => s.Value > 30.0);
        }

        return await query.ToListAsync();
    }
}