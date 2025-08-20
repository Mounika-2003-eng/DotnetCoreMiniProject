namespace CARS.Api.Domain;
public class Evidence {
    public int EvidenceId { get; set; }
    public string Description { get; set; } = string.Empty;
    public string LocationFound { get; set; } = string.Empty;
    public int IncidentId { get; set; }
    public Incident Incident { get; set; } = default!;
}
