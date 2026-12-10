using AttendanceMonitoring.Tests.Fakes;
using AttendanceMonitoring.Web.Modules.Attendance.Models;
using Xunit;

namespace AttendanceMonitoring.Tests.Attendance;

//evidence for FR02 a student registers their own attendance
public class RegisterOwnAttendanceTests
{
    private readonly AttendanceTestSetup _setup = new();

    [Fact]
    public void Enrolled_student_can_register_on_an_open_session()
    {
        // Act
        var result = _setup.Service.RegisterOwnAttendance(
            "student1", FakeAcademicStructureLookup.OpenSessionMod1);

        //assert: it worked and a present record was saved
        Assert.True(result.Success);

        var record = _setup.Storage.GetById(
            AttendanceRecord.BuildId(FakeAcademicStructureLookup.OpenSessionMod1, "student1"));

        Assert.NotNull(record);
        Assert.Equal(AttendanceStatus.Present, record!.Status);
        Assert.Equal("student1", record.RecordedByUserId);
    }
}