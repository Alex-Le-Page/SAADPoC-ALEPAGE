using AttendanceMonitoring.Web.Modules.AcademicStructure.Contracts;
using AttendanceMonitoring.Web.Modules.Attendance.Data;
using AttendanceMonitoring.Web.Modules.Attendance.Models;
using AttendanceMonitoring.Web.Shared;
using AttendanceMonitoring.Web.Modules.IdentityAccess.Contracts;

namespace AttendanceMonitoring.Web.Modules.Attendance.Services;

public class AttendanceService
{
    private readonly AttendanceStorage _storage;
    private readonly IAcademicStructureLookup _academic; // contract 2
    private readonly IAccessPolicy _access;              // contract 1

    public AttendanceService(AttendanceStorage storage, IAcademicStructureLookup academic, IAccessPolicy access)
    {
        _storage = storage;
        _academic = academic;
        _access = access;
    }

    //a student registers their own attendance.
    //I use rules that are checked in order, the first one that fails stops it
    public OperationResult RegisterOwnAttendance(string studentId, string sessionId)
    {
        //first rule is that the session must exist.
        var session = _academic.GetSession(sessionId);
        if (session == null)
            return OperationResult.Fail("That session does not exist.");

        //second rule is that the student must be enrolled on the session's module
        if (!_academic.IsStudentEnrolled(studentId, session.ModuleId))
            return OperationResult.Fail("You are not enrolled on this module.");
        

        
        //third rule is that registration is only possible while the session is running
        var now = DateTime.UtcNow;
        if (!IsOpen(session, now))
            return OperationResult.Fail("Registration is only open while the session is running.");

        //last rule is that there is only one registration per student per session
        var record = new AttendanceRecord
        {
            Id = AttendanceRecord.BuildId(sessionId, studentId),
            SessionId = sessionId,
            ModuleId = session.ModuleId,
            StudentId = studentId,
            Status = AttendanceStatus.Present,
            RecordedAtUtc = now,
            RecordedByUserId = studentId
        };

        if (!_storage.TryInsert(record))
            return OperationResult.Fail("You have already registered for this session.");

        return OperationResult.Ok($"Registered as present: {session.ModuleTitle}, {session.Title}.");
    }

    //the lines for the "Register attendance" page
    public List<SessionRow> GetSessionRows(string studentId)
    {
        var now = DateTime.UtcNow;

        var registeredSessionIds = _storage.GetByStudent(studentId)
            .Select(r => r.SessionId)
            .ToHashSet();

        return _academic.GetSessionsForStudent(studentId)
            .Select(s => new SessionRow
            {
                Session = s,
                IsOpen = IsOpen(s, now),
                AlreadyRegistered = registeredSessionIds.Contains(s.Id)
            })
            .ToList();
    }

    //the sessions on the tutor's "Manage attendance" list
    public List<SessionSummary> GetTutorSessions(string tutorId) =>
        _academic.GetSessionsForTutor(tutorId);

    //this is the class list for one session (null if doesnt exist or this user doesnt manage it)
    public SessionRegisterView? GetSessionRegister(string userId, string role, string sessionId)
    {
        var session = _academic.GetSession(sessionId);
        if (session == null) return null;

        var module = _academic.GetModule(session.ModuleId);
        if (module == null || !_access.CanManageModuleAttendance(userId, role, module.TutorId))
            return null;

        var records = _storage.GetBySession(sessionId).ToDictionary(r => r.StudentId);

        var lines = _academic.GetStudentsInModule(session.ModuleId)
            .Select(student =>
            {
                var record = records.GetValueOrDefault(student.Id);
                return new StudentLine
                {
                    StudentId = student.Id,
                    StudentName = student.Name,
                    Status = record?.Status,
                    CorrectionCount = record?.Corrections.Count ?? 0
                };
            })
            .ToList();

        return new SessionRegisterView { Session = session, Students = lines };
    }

    //tutor can record a status for a student who has no record 
    public OperationResult RecordManually(
        string userId, string role, string sessionId, string studentId, AttendanceStatus status)
    {
        //session must exist
        var session = _academic.GetSession(sessionId);
        if (session == null)
            return OperationResult.Fail("That session does not exist.");

        //only the tutor of this module can edit
        var module = _academic.GetModule(session.ModuleId);
        if (module == null || !_access.CanManageModuleAttendance(userId, role, module.TutorId))
            return OperationResult.Fail("You do not have permission to record attendance for this module.");

        //the student has to be enrolled on the module
        if (!_academic.IsStudentEnrolled(studentId, session.ModuleId))
            return OperationResult.Fail("That student is not enrolled on this module.");

        //just checks they pick a valid status
        if (!Enum.IsDefined(status))
            return OperationResult.Fail("That is not an allowed status.");

        //cant edit before session started
        var now = DateTime.UtcNow;
        if (now < session.StartTimeUtc)
            return OperationResult.Fail("You cannot record attendance for a session that has not started.");

        //makes sure there is only one record per student per session and changing one is an override
        var record = new AttendanceRecord
        {
            Id = AttendanceRecord.BuildId(sessionId, studentId),
            SessionId = sessionId,
            ModuleId = session.ModuleId,
            StudentId = studentId,
            Status = status,
            RecordedAtUtc = now,
            RecordedByUserId = userId
        };

        if (!_storage.TryInsert(record))
            return OperationResult.Fail("This student already has a record for this session. Use override to change it.");

        return OperationResult.Ok("Attendance recorded.");
    }

    

    private static bool IsOpen(SessionSummary session, DateTime now) =>
        now >= session.StartTimeUtc && now <= session.EndTimeUtc;
}