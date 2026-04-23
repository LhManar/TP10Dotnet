using System.ComponentModel.DataAnnotations;

namespace DashboardData.Models;

public class SensorData
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Le nom doit faire entre 3 et 50 caractères.")]
    public string Name { get; set; } = string.Empty;

    public string Type { get; set; } = "Temperature";
    public DateTime LastUpdate { get; set; } = DateTime.Now;

    [Range(-50.0, 150.0, ErrorMessage = "La valeur doit être comprise entre -50.0 et 150.0")]
    public double Value { get; set; }
    
    public int LocationId { get; set; }
    public Location? Location { get; set; }

    public ICollection<Tag> Tags { get; set; } = new List<Tag>();
    public ICollection<SensorValueHistory> Values { get; set; } = new List<SensorValueHistory>();
}

public class LocationStat
{
    public string LocationName { get; set; } = string.Empty;
    public double AverageValue { get; set; }
}

public class LocationCountStat
{
    public string LocationName { get; set; } = string.Empty;
    public int Count { get; set; }
}