namespace NADRA_CitizenSystem.Models;

// Citizen data model used by the registration and database layers.
public sealed class Citizen
{
    public int CitizenId { get; set; }
    public string CNIC { get; set; } = "";
    public string FullName { get; set; } = "";
    public string FatherName { get; set; } = "";
    public DateTime DateOfBirth { get; set; } = DateTime.Today;
    public string Gender { get; set; } = "";
    public string Address { get; set; } = "";
    public string Province { get; set; } = "";
    public string MaritalStatus { get; set; } = "";
    public string? PhotoPath { get; set; }
}
