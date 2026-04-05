namespace DashboardData.Models;

public class SensorValueHistory
{
    public int Id { get; set; }
    public double Value { get; set; } // Changé MeasuredValue -> Value
    public DateTime Timestamp { get; set; } // Changé Date -> Timestamp
    public int SensorDataId { get; set; }
    public SensorData? SensorData { get; set; }
}