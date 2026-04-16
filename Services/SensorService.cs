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

    public async Task<List<SensorData>> GetSensorsAsync()
    {
        // On inclut 'Location' pour afficher le nom du lieu dans le Dashboard
        return await _context.Sensors
            .Include(s => s.Location)
            .ToListAsync();
    }

    public async Task<List<Location>> GetLocationsAsync()
    {
        return await _context.Locations.ToListAsync();
    }

    public async Task<SensorData?> GetSensorByIdAsync(int id)
    {
        return await _context.Sensors
            .Include(s => s.Location)
            .Include(s => s.Values) // Historique des valeurs
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    // --- ACTIONS ÉCRITURE ---

    public async Task AddSensorAsync(SensorData sensor)
    {
        sensor.LastUpdate = DateTime.Now;
        
        // Initialiser l'historique si nécessaire
        if (sensor.Values == null) sensor.Values = new List<SensorValueHistory>();

        // Ajouter la première valeur à l'historique
        sensor.Values.Add(new SensorValueHistory 
        { 
            Value = sensor.Value, 
            Timestamp = DateTime.Now 
        });

        _context.Sensors.Add(sensor);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateSensorAsync(SensorData sensor)
    {
        sensor.LastUpdate = DateTime.Now;

        // On ajoute la nouvelle valeur à l'historique lors d'une mise à jour
        if (sensor.Values == null) sensor.Values = new List<SensorValueHistory>();
        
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

    public async Task AddLocationAsync(Location location)
    {
        _context.Locations.Add(location);
        await _context.SaveChangesAsync();
    }

    // --- STATISTIQUES ---

    public async Task<int> GetTotalCountAsync() 
        => await _context.Sensors.CountAsync();

    public async Task<double> GetAverageValueAsync() 
        => await _context.Sensors.AnyAsync() ? await _context.Sensors.AverageAsync(s => s.Value) : 0;

    public async Task<double> GetMaxValueAsync() 
        => await _context.Sensors.AnyAsync() ? await _context.Sensors.MaxAsync(s => s.Value) : 0;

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
            .Include(s => s.Location)
            .GroupBy(s => s.Location.Name)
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
            .Include(s => s.Location) // On inclut la table Location pour avoir le nom
            .GroupBy(s => s.Location!.Name) // On groupe par le nom du lieu
            .Select(g => new LocationCountStat
            {
                LocationName = g.Key ?? "Inconnu", // La clé du groupe est le nom du lieu
                Count = g.Count()                  // On compte le nombre d'éléments dans chaque groupe
            })
            .ToListAsync();
    }
}