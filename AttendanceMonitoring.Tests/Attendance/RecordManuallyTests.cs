using AttendanceMonitoring.Tests.Fakes;
using AttendanceMonitoring.Web.Modules.Attendance.Models;
using Xunit;

namespace AttendanceMonitoring.Tests.Attendance;

//evidence for FR04 tutor manual entry and NFR07 role and scope
//one test per rule in AttendanceService.RecordManually
public class RecordManuallyTests
{
    private readonly AttendanceTestSetup _setup = new();

    private const string OpenMod1 = FakeAcademicStructureLookup.OpenSessionMod1;

    private AttendanceRecord? StoredRecord(string sessionId, string studentId) =>
        _setup.Storage.GetById(AttendanceRecord.BuildId(sessionId, studentId));

    [Fact]
    public void Tutor_of_the_module_can_record_a_status()
    {
        var result = _setup.Service.RecordManually(
            "tutor1", "Tutor", OpenMod1, "student1", AttendanceStatus.Absent);

        Assert.True(result.Success);

        var record = StoredRecord(OpenMod1, "student1");
        Assert.NotNull(record);
        Assert.Equal(AttendanceStatus.Absent, record!.Status);
        Assert.Equal("tutor1", record.RecordedByUserId);
    }

    [Fact]
    public void Tutor_can_record_for_a_session_that_has_already_ended()
    {
        //manual entry is allowed after the session, only future sessions are blocked
        var result = _setup.Service.RecordManually(
            "tutor1", "Tutor", FakeAcademicStructureLookup.PastSessionMod1, "student1", AttendanceStatus.Present);

        Assert.True(result.Success);
    }

    [Fact]
    public void Tutor_of_a_different_module_is_refused()
    {
        //NFR07 scope rule tutor2 teaches mod2 not mod1.
        var result = _setup.Service.RecordManually(
            "tutor2", "Tutor", OpenMod1, "student1", AttendanceStatus.Present);

        Assert.False(result.Success);
        Assert.Contains("permission", result.Message);
        Assert.Null(StoredRecord(OpenMod1, "student1"));
    }

    [Fact]
    public void Student_cannot_record_attendance_as_a_tutor()
    {
        //role rule its the wrong role
        var result = _setup.Service.RecordManually(
            "student1", "Student", OpenMod1, "student1", AttendanceStatus.Present);

        Assert.False(result.Success);
        Assert.Contains("permission", result.Message);
        Assert.Null(StoredRecord(OpenMod1, "student1"));
    }

    [Fact]
    public void Administrator_cannot_record_attendance()
    {
        var result = _setup.Service.RecordManually(
            "admin1", "Administrator", OpenMod1, "student1", AttendanceStatus.Present);

        Assert.False(result.Success);
        Assert.Null(StoredRecord(OpenMod1, "student1"));
    }

    [Fact]
    public void Student_not_enrolled_on_the_module_is_refused()
    {
        //student4 is only on mod2
        var result = _setup.Service.RecordManually(
            "tutor1", "Tutor", OpenMod1, "student4", AttendanceStatus.Present);

        Assert.False(result.Success);
        Assert.Contains("not enrolled", result.Message);
        Assert.Null(StoredRecord(OpenMod1, "student4"));
    }

    [Fact]
    public void Recording_for_a_session_that_has_not_started_is_refused()
    {
        var result = _setup.Service.RecordManually(
            "tutor1", "Tutor", FakeAcademicStructureLookup.FutureSessionMod1, "student1", AttendanceStatus.Present);

        Assert.False(result.Success);
        Assert.Contains("has not started", result.Message);
    }

    [Fact]
    public void A_status_that_is_not_allowed_is_refused()
    {
        //99 isnt one of the statuses
        var result = _setup.Service.RecordManually(
            "tutor1", "Tutor", OpenMod1, "student1", (AttendanceStatus)99);

        Assert.False(result.Success);
        Assert.Contains("not an allowed status", result.Message);
        Assert.Null(StoredRecord(OpenMod1, "student1"));
    }

    [Fact]
    public void Student_who_already_has_a_record_is_refused_and_the_record_is_unchanged()
    {
        _setup.Service.RecordManually("tutor1", "Tutor", OpenMod1, "student1", AttendanceStatus.Present);

        var second = _setup.Service.RecordManually(
            "tutor1", "Tutor", OpenMod1, "student1", AttendanceStatus.Absent);

        Assert.False(second.Success);
        Assert.Contains("already has a record", second.Message);
        Assert.Equal(AttendanceStatus.Present, StoredRecord(OpenMod1, "student1")!.Status);
    }

    [Fact]
    public void Unknown_session_is_refused()
    {
        var result = _setup.Service.RecordManually(
            "tutor1", "Tutor", "no-such-session", "student1", AttendanceStatus.Present);

        Assert.False(result.Success);
        Assert.Contains("does not exist", result.Message);
    }
}