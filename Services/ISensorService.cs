using DashboardData.Models;

namespace DashboardData.Services;

public interface ISensorService
{
    Task<List<SensorData>> GetSensorsAsync();
    Task<SensorData?> GetSensorByIdAsync(int id);
    Task AddSensorAsync(SensorData sensor);
    Task UpdateSensorAsync(SensorData sensor);
    Task DeleteSensorAsync(int id);
    
    // Ces méthodes doivent être ici :
    Task AddLocationAsync(Location location);
    Task<List<Location>> GetLocationsAsync();
    Task<List<SensorData>> GetCriticalSensorsAsync(double threshold);
    
    // Stats et Recherche
    Task<int> GetTotalCountAsync();
    Task<double> GetAverageValueAsync();
    Task<double> GetMaxValueAsync();
    Task<List<LocationStat>> GetAverageValueByLocationAsync();
    Task<List<LocationCountStat>> GetSensorCountByLocationAsync();
    Task<List<SensorData>> SearchSensorsAsync(string? location, string? text, bool criticalOnly);
}