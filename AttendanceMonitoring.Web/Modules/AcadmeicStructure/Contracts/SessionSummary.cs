namespace AttendanceMonitoring.Web.Modules.AcademicStructure.Contracts;

//what other modules know about a session
public record SessionSummary(
    string Id,
    string ModuleId,
    string ModuleTitle,
    string Title,
    DateTime StartTimeUtc,
    DateTime EndTimeUtc);