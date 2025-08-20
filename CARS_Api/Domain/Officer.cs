namespace CARS.Api.Domain;
public class Officer {
    public int OfficerId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string BadgeNumber { get; set; } = string.Empty;
    public string Rank { get; set; } = string.Empty;
    public string ContactInfo { get; set; } = string.Empty;
    public int AgencyId { get; set; }
    public Agency Agency { get; set; } = default!;
    public ICollection<Report> Reports { get; set; } = new List<Report>();
}
