using AttendanceMonitoring.Web.Modules.AcademicStructure.Contracts;
using AttendanceMonitoring.Web.Modules.Attendance.Data;
using AttendanceMonitoring.Web.Modules.Attendance.Models;
using AttendanceMonitoring.Web.Shared;

namespace AttendanceMonitoring.Web.Modules.Attendance.Services;

public class AttendanceService
{
    private readonly AttendanceStorage _storage;
    private readonly IAcademicStructureLookup _academic; //contract 2

    public AttendanceService(AttendanceStorage storage, IAcademicStructureLookup academic)
    {
        _storage = storage;
        _academic = academic;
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

    private static bool IsOpen(SessionSummary session, DateTime now) =>
        now >= session.StartTimeUtc && now <= session.EndTimeUtc;
}