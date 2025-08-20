namespace CARS.Api.Domain;
public class Case {
    public int CaseId { get; set; }
    public string CaseDescription { get; set; } = string.Empty;
    public ICollection<CaseIncident> CaseIncidents { get; set; } = new List<CaseIncident>();
}
public class CaseIncident {
    public int CaseId { get; set; }
    public Case Case { get; set; } = default!;
    public int IncidentId { get; set; }
    public Incident Incident { get; set; } = default!;
}
