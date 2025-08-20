namespace CARS.Api.Domain;
public class Incident {
    public int IncidentId { get; set; }
    public string IncidentType { get; set; } = string.Empty;
    public DateTime IncidentDate { get; set; }
    public string Location { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = "Open";
    public int? VictimId { get; set; }
    public Victim? Victim { get; set; }
    public int? SuspectId { get; set; }
    public Suspect? Suspect { get; set; }
    public int AgencyId { get; set; }
    public Agency Agency { get; set; } = default!;
    public ICollection<Evidence> Evidence { get; set; } = new List<Evidence>();
    public ICollection<Report> Reports { get; set; } = new List<Report>();
    public ICollection<CaseIncident> CaseIncidents { get; set; } = new List<CaseIncident>();
}
