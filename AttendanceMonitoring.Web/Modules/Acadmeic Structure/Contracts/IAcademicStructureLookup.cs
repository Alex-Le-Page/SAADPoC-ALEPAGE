namespace AttendanceMonitoring.Web.Modules.AcademicStructure.Contracts;

//contract 2 - the only way other modules can ask
//academic structure about sessions, modules and enrolments
public interface IAcademicStructureLookup
{
    //gets the session with this id or null if there isn't one
    SessionSummary? GetSession(string sessionId);

    // The university module with this id, or null if there isn't one.
    ModuleSummary? GetModule(string moduleId);

    //checks student is enrolled in module
    bool IsStudentEnrolled(string studentId, string moduleId);

    //gets list of every session of every module this student is enrolled on
    List<SessionSummary> GetSessionsForStudent(string studentId);

    //every session of every module this tutor teaches
    List<SessionSummary> GetSessionsForTutor(string tutorId);

    //the students enrolled on a module
    List<StudentSummary> GetStudentsInModule(string moduleId);
}