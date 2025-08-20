namespace CARS.Api.Domain;
public class Suspect {
    public int SuspectId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string Gender { get; set; } = string.Empty;
    public string ContactInfo { get; set; } = string.Empty;
    public ICollection<Incident> Incidents { get; set; } = new List<Incident>();
}
