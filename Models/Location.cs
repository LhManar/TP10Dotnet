using System.ComponentModel.DataAnnotations;
namespace DashboardData.Models;
public class Location
{
    [Key]
    public int Id { get; set; }
    // Initialisez avec string.Empty pour éviter les warnings
    public string Name { get; set; } = string.Empty; 
    public string Building { get; set; } = string.Empty;
    
    public ICollection<SensorData> Sensors { get; set; }=new List<SensorData>();
}