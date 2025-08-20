namespace CARS.Api.Domain;
public class Agency {
    public int AgencyId { get; set; }
    public string AgencyName { get; set; } = string.Empty;
    public string Jurisdiction { get; set; } = string.Empty;
    public string ContactInfo { get; set; } = string.Empty;
    public ICollection<Officer> Officers { get; set; } = new List<Officer>();
    public ICollection<Incident> Incidents { get; set; } = new List<Incident>();
}
