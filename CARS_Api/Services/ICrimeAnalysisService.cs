using CARS.Api.Domain;

namespace CARS.Api.Services;
public interface ICrimeAnalysisService
{
    Task<bool> CreateIncidentAsync(Incident incident);
    Task<bool> UpdateIncidentStatusAsync(int incidentId, string status);
    Task<IReadOnlyCollection<Incident>> GetIncidentsInDateRangeAsync(DateTime start, DateTime end);
    Task<IReadOnlyCollection<Incident>> SearchIncidentsAsync(string incidentType);
    Task<Report> GenerateIncidentReportAsync(int incidentId, int officerId, string details);
    Task<Case> CreateCaseAsync(string caseDescription, IEnumerable<int> incidentIds);
    Task<Case?> GetCaseDetailsAsync(int caseId);
    Task<bool> UpdateCaseDetailsAsync(Case updated);
    Task<IReadOnlyCollection<Case>> GetAllCasesAsync();
}
