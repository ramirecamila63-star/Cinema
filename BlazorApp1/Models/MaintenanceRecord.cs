namespace BlazorApp1.Models;

public class MaintenanceRecord
{
    public string Id { get; set; } = string.Empty;
    public string SalaId { get; set; } = string.Empty;
    public string TechnicianName { get; set; } = string.Empty;
    public string MaintenanceType { get; set; } = string.Empty;
    public string ProjectorStatus { get; set; } = string.Empty;
    public string SoundStatus { get; set; } = string.Empty;
    public double Temperature { get; set; }
    public string SeatsCondition { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}