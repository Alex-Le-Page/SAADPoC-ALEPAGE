using AttendanceMonitoring.Web.Modules.AcademicStructure.Contracts;
using AttendanceMonitoring.Web.Modules.Attendance.Data;
using AttendanceMonitoring.Web.Modules.Attendance.Models;
using AttendanceMonitoring.Web.Shared;
using AttendanceMonitoring.Web.Modules.IdentityAccess.Contracts;

namespace AttendanceMonitoring.Web.Modules.Attendance.Services;

public class AttendanceService
{
    private readonly IAttendanceStorage _storage;
    private readonly IAcademicStructureLookup _academic; //contract 2
    private readonly IAccessPolicy _access;              //contract 1

    public AttendanceService(IAttendanceStorage storage, IAcademicStructureLookup academic, IAccessPolicy access)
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

    //tutor changes an existing status and a reason is required. Old value is kept in the record change history
    public OperationResult OverrideStatus(
        string userId, string role, string sessionId, string studentId,
        AttendanceStatus newStatus, string? reason)
    {
        //checks the session exists
        var session = _academic.GetSession(sessionId);
        if (session == null)
            return OperationResult.Fail("That session does not exist.");

        //checks roles again
        var module = _academic.GetModule(session.ModuleId);
        if (module == null || !_access.CanManageModuleAttendance(userId, role, module.TutorId))
            return OperationResult.Fail("You do not have permission to change attendance for this module.");

        //checks status is allowed
        if (!Enum.IsDefined(newStatus))
            return OperationResult.Fail("That is not an allowed status.");

        //checks a reason is given
        reason = reason?.Trim();
        if (string.IsNullOrEmpty(reason))
            return OperationResult.Fail("A reason is required to change attendance.");
        if (reason.Length > 500)
            return OperationResult.Fail("The reason must be 500 characters or fewer.");

        //has to be a record that can be changed
        var record = _storage.GetById(AttendanceRecord.BuildId(sessionId, studentId));
        if (record == null)
            return OperationResult.Fail("There is no record to change. Record attendance first.");

        //status has to change cant set to the same
        if (record.Status == newStatus)
            return OperationResult.Fail("The record already has that status.");

        //add to the history then change the status
        record.Corrections.Add(new AttendanceCorrection
        {
            PreviousStatus = record.Status,
            NewStatus = newStatus,
            ChangedByUserId = userId,
            ChangedAtUtc = DateTime.UtcNow,
            Reason = reason
        });
        record.Status = newStatus;

        _storage.Replace(record);

        return OperationResult.Ok("Attendance updated. The change has been added to the history.");
    }

    //change history for one students record, or null if there is none or they dont manage the session
    public StudentHistoryView? GetHistory(string userId, string role, string sessionId, string studentId)
    {
        var session = _academic.GetSession(sessionId);
        if (session == null) return null;

        var module = _academic.GetModule(session.ModuleId);
        if (module == null || !_access.CanManageModuleAttendance(userId, role, module.TutorId))
            return null;

        var record = _storage.GetById(AttendanceRecord.BuildId(sessionId, studentId));
        if (record == null) return null;

        var student = _academic.GetStudentsInModule(session.ModuleId)
            .FirstOrDefault(s => s.Id == studentId);

        return new StudentHistoryView
        {
            StudentName = student?.Name ?? studentId,
            Session = session,
            //if it was corrected then the original is what the first correction replaced
            OriginalStatus = record.Corrections.Count > 0
                ? record.Corrections[0].PreviousStatus
                : record.Status,
            RecordedByUserId = record.RecordedByUserId,
            RecordedAtUtc = record.RecordedAtUtc,
            CurrentStatus = record.Status,
            Corrections = record.Corrections
        };
    }
    

    private static bool IsOpen(SessionSummary session, DateTime now) =>
        now >= session.StartTimeUtc && now <= session.EndTimeUtc;
}