using CARS.Api.Data;
using CARS.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace CARS.Api.Services;
public class CrimeAnalysisService : ICrimeAnalysisService
{
    private readonly CarsDbContext _db;
    public CrimeAnalysisService(CarsDbContext db) => _db = db;

    public async Task<bool> CreateIncidentAsync(Incident incident)
    {
        _db.Incidents.Add(incident);
        return await _db.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateIncidentStatusAsync(int incidentId, string status)
    {
        var inc = await _db.Incidents.FindAsync(incidentId);
        if (inc is null) return false;
        inc.Status = status;
        return await _db.SaveChangesAsync() > 0;
    }

    public async Task<IReadOnlyCollection<Incident>> GetIncidentsInDateRangeAsync(DateTime start, DateTime end) =>
        await _db.Incidents.Where(i => i.IncidentDate >= start && i.IncidentDate <= end).ToListAsync();

    public async Task<IReadOnlyCollection<Incident>> SearchIncidentsAsync(string incidentType) =>
        await _db.Incidents.Where(i => i.IncidentType == incidentType).ToListAsync();

    public async Task<Report> GenerateIncidentReportAsync(int incidentId, int officerId, string details)
    {
        var report = new Report {
            IncidentId = incidentId,
            ReportingOfficerId = officerId,
            ReportDate = DateTime.UtcNow,
            ReportDetails = details,
            Status = "Finalized"
        };
        _db.Reports.Add(report);
        await _db.SaveChangesAsync();
        return report;
    }

    public async Task<Case> CreateCaseAsync(string caseDescription, IEnumerable<int> incidentIds)
    {
        var c = new Case { CaseDescription = caseDescription };
        foreach (var id in incidentIds)
            c.CaseIncidents.Add(new CaseIncident { IncidentId = id, Case = c });
        _db.Cases.Add(c);
        await _db.SaveChangesAsync();
        return c;
    }

    public async Task<Case?> GetCaseDetailsAsync(int caseId) =>
        await _db.Cases
                 .Include(x => x.CaseIncidents)
                 .ThenInclude(ci => ci.Incident)
                 .FirstOrDefaultAsync(x => x.CaseId == caseId);

    public async Task<bool> UpdateCaseDetailsAsync(Case updated)
    {
        _db.Cases.Update(updated);
        return await _db.SaveChangesAsync() > 0;
    }

    public async Task<IReadOnlyCollection<Case>> GetAllCasesAsync() =>
        await _db.Cases.Include(c => c.CaseIncidents).ToListAsync();
}
