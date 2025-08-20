namespace CARS.Api.Domain;
public class Report {
    public int ReportId { get; set; }
    public int IncidentId { get; set; }
    public Incident Incident { get; set; } = default!;
    public int ReportingOfficerId { get; set; }
    public Officer ReportingOfficer { get; set; } = default!;
    public DateTime ReportDate { get; set; }
    public string ReportDetails { get; set; } = string.Empty;
    public string Status { get; set; } = "Draft";
}
