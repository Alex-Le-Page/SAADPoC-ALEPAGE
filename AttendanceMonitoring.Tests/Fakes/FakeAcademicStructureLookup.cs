using AttendanceMonitoring.Web.Modules.AcademicStructure.Contracts;

namespace AttendanceMonitoring.Tests.Fakes;

//in memory stand in for the Academic Structure module for testing
//data mirrors seed data tutor1 teaches mod1, tutor2 teaches mod2
public class FakeAcademicStructureLookup : IAcademicStructureLookup
{
    //session ids so tests  refer to them with name
    public const string OpenSessionMod1 = "open-mod1";
    public const string OpenSessionMod2 = "open-mod2";
    public const string FutureSessionMod1 = "future-mod1";
    public const string PastSessionMod1 = "past-mod1";

    private readonly List<ModuleSummary> _modules = new()
    {
        new ModuleSummary("mod1", "SAAD101", "Software Architecture and Design", "tutor1"),
        new ModuleSummary("mod2", "DBS102", "Database Systems", "tutor2")
    };

    //student1 is on mod1 only and student2 is on both but student4 is on mod2 only
    //student5 is on neither
    private readonly List<(string StudentId, string StudentName, string ModuleId)> _enrolments = new()
    {
        ("student1", "Aisha Khan", "mod1"),
        ("student2", "Ben Carter", "mod1"),
        ("student2", "Ben Carter", "mod2"),
        ("student4", "Dan Moore", "mod2")
    };

    private readonly List<SessionSummary> _sessions;

    public FakeAcademicStructureLookup()
    {
        //times are relative to now so open is open when the test runs
        var now = DateTime.UtcNow;
        _sessions = new()
        {
            new SessionSummary(OpenSessionMod1, "mod1", "Software Architecture and Design",
                "Lecture (open)", now.AddMinutes(-10), now.AddMinutes(110)),
            new SessionSummary(OpenSessionMod2, "mod2", "Database Systems",
                "Seminar (open)", now.AddMinutes(-10), now.AddMinutes(50)),
            new SessionSummary(FutureSessionMod1, "mod1", "Software Architecture and Design",
                "Lab (tomorrow)", now.AddDays(1), now.AddDays(1).AddHours(2)),
            new SessionSummary(PastSessionMod1, "mod1", "Software Architecture and Design",
                "Lecture (last week)", now.AddDays(-7), now.AddDays(-7).AddHours(2))
        };
    }

    public SessionSummary? GetSession(string sessionId) =>
        _sessions.FirstOrDefault(s => s.Id == sessionId);

    public ModuleSummary? GetModule(string moduleId) =>
        _modules.FirstOrDefault(m => m.Id == moduleId);

    public bool IsStudentEnrolled(string studentId, string moduleId) =>
        _enrolments.Any(e => e.StudentId == studentId && e.ModuleId == moduleId);

    public List<SessionSummary> GetSessionsForStudent(string studentId)
    {
        var moduleIds = _enrolments.Where(e => e.StudentId == studentId).Select(e => e.ModuleId).ToList();
        return _sessions.Where(s => moduleIds.Contains(s.ModuleId)).OrderBy(s => s.StartTimeUtc).ToList();
    }

    public List<SessionSummary> GetSessionsForTutor(string tutorId)
    {
        var moduleIds = _modules.Where(m => m.TutorId == tutorId).Select(m => m.Id).ToList();
        return _sessions.Where(s => moduleIds.Contains(s.ModuleId)).OrderBy(s => s.StartTimeUtc).ToList();
    }

    public List<StudentSummary> GetStudentsInModule(string moduleId) =>
        _enrolments.Where(e => e.ModuleId == moduleId)
                   .OrderBy(e => e.StudentName)
                   .Select(e => new StudentSummary(e.StudentId, e.StudentName))
                   .ToList();
}