namespace AttendanceMonitoring.Web.Modules.AcademicStructure.Contracts;

//what other modules know about a university module
public record ModuleSummary(
    string Id,
    string Code,
    string Title,
    string TutorId);