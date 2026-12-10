using AttendanceMonitoring.Tests.Fakes;
using AttendanceMonitoring.Web.Modules.Attendance.Models;
using Xunit;

namespace AttendanceMonitoring.Tests.Attendance;

//evidence for FR02 a student registers their own attendance
//one test per rule in AttendanceService.RegisterOwnAttendance
public class RegisterOwnAttendanceTests
{
    private readonly AttendanceTestSetup _setup = new();

    [Fact]
    public void Enrolled_student_can_register_on_an_open_session()
    {
        var result = _setup.Service.RegisterOwnAttendance(
            "student1", FakeAcademicStructureLookup.OpenSessionMod1);

        Assert.True(result.Success);

        var record = _setup.Storage.GetById(
            AttendanceRecord.BuildId(FakeAcademicStructureLookup.OpenSessionMod1, "student1"));

        Assert.NotNull(record);
        Assert.Equal(AttendanceStatus.Present, record!.Status);
        Assert.Equal("student1", record.RecordedByUserId);
    }

    [Fact]
    public void Student_not_enrolled_on_the_module_is_refused()
    {
        //student1 is on mod1 but this is mod2 session
        var result = _setup.Service.RegisterOwnAttendance(
            "student1", FakeAcademicStructureLookup.OpenSessionMod2);

        Assert.False(result.Success);
        Assert.Contains("not enrolled", result.Message);
        Assert.Empty(_setup.Storage.GetByStudent("student1"));
    }

    [Fact]
    public void Student_with_no_enrolments_is_refused()
    {
        //student5 isnt on any module
        var result = _setup.Service.RegisterOwnAttendance(
            "student5", FakeAcademicStructureLookup.OpenSessionMod1);

        Assert.False(result.Success);
        Assert.Empty(_setup.Storage.GetByStudent("student5"));
    }

    [Fact]
    public void Registration_before_the_session_starts_is_refused()
    {
        var result = _setup.Service.RegisterOwnAttendance(
            "student1", FakeAcademicStructureLookup.FutureSessionMod1);

        Assert.False(result.Success);
        Assert.Contains("only open while the session is running", result.Message);
        Assert.Empty(_setup.Storage.GetByStudent("student1"));
    }

    [Fact]
    public void Registration_after_the_session_has_ended_is_refused()
    {
        var result = _setup.Service.RegisterOwnAttendance(
            "student1", FakeAcademicStructureLookup.PastSessionMod1);

        Assert.False(result.Success);
        Assert.Contains("only open while the session is running", result.Message);
        Assert.Empty(_setup.Storage.GetByStudent("student1"));
    }

    [Fact]
    public void Registering_twice_for_the_same_session_is_refused()
    {
        var first = _setup.Service.RegisterOwnAttendance(
            "student1", FakeAcademicStructureLookup.OpenSessionMod1);
        var second = _setup.Service.RegisterOwnAttendance(
            "student1", FakeAcademicStructureLookup.OpenSessionMod1);

        Assert.True(first.Success);
        Assert.False(second.Success);
        Assert.Contains("already registered", second.Message);

        //still just one record
        Assert.Single(_setup.Storage.GetByStudent("student1"));
    }

    [Fact]
    public void Unknown_session_is_refused()
    {
        var result = _setup.Service.RegisterOwnAttendance("student1", "no-such-session");

        Assert.False(result.Success);
        Assert.Contains("does not exist", result.Message);
    }
}