using DashboardData.Models;

namespace DashboardData.Services;

public interface ISensorService
{
    Task<List<SensorData>> GetSensorsAsync();
    Task<List<SensorData>> GetCriticalSensorsAsync(double threshold);
    Task<int> GetTotalCountAsync();
    Task<double> GetAverageValueAsync();
    Task<double> GetMaxValueAsync();
    Task<List<Location>> GetLocationsAsync();
    Task<SensorData?> GetSensorByIdAsync(int id);
    Task AddSensorAsync(SensorData sensor);
    Task UpdateSensorAsync(SensorData sensor);
    Task DeleteSensorAsync(int id);
    Task AddLocationAsync(Location location); // Ajouté pour le formulaire de lieux
    Task<List<LocationStat>> GetAverageValueByLocationAsync();
    Task<List<LocationCountStat>> GetSensorCountByLocationAsync();
}