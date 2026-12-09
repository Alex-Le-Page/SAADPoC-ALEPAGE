using AttendanceMonitoring.Web.Modules.AcademicStructure.Contracts;
using AttendanceMonitoring.Web.Modules.AcademicStructure.Data;
using AttendanceMonitoring.Web.Modules.AcademicStructure.Models;

namespace AttendanceMonitoring.Web.Modules.AcademicStructure.Services;

//this implements the contract, reads from module's storage and
//converts internal models into the summaries other modules see
public class AcademicStructureService : IAcademicStructureLookup
{
    private readonly AcademicStructureStorage _storage;

    public AcademicStructureService(AcademicStructureStorage storage)
    {
        _storage = storage;
    }

    public SessionSummary? GetSession(string sessionId)
    {
        var session = _storage.GetSessionById(sessionId);
        return session == null ? null : ToSummary(session);
    }

    public ModuleSummary? GetModule(string moduleId)
    {
        var module = _storage.GetModuleById(moduleId);
        return module == null
            ? null
            : new ModuleSummary(module.Id, module.Code, module.Title, module.TutorId);
    }

    public bool IsStudentEnrolled(string studentId, string moduleId) =>
        _storage.IsEnrolled(studentId, moduleId);

    public List<SessionSummary> GetSessionsForStudent(string studentId)
    {
        var moduleIds = _storage.GetEnrolledModuleIds(studentId);
        var sessions = _storage.GetSessionsForModules(moduleIds);
        return sessions.Select(ToSummary).ToList();
    }

    //turn internal Session model into the public summary
    private SessionSummary ToSummary(Session session)
    {
        var module = _storage.GetModuleById(session.ModuleId);
        return new SessionSummary(
            session.Id,
            session.ModuleId,
            module?.Title ?? "Unknown module",
            session.Title,
            session.StartTimeUtc,
            session.EndTimeUtc);
    }

    public List<SessionSummary> GetSessionsForTutor(string tutorId)
    {
        var moduleIds = _storage.GetModuleIdsTaughtBy(tutorId);
        return _storage.GetSessionsForModules(moduleIds).Select(ToSummary).ToList();
    }

    public List<StudentSummary> GetStudentsInModule(string moduleId) =>
        _storage.GetEnrolmentsForModule(moduleId)
                .Select(e => new StudentSummary(e.StudentId, e.StudentName))
                .ToList();
}