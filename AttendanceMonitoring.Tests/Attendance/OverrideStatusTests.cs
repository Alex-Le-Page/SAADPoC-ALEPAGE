using AttendanceMonitoring.Tests.Fakes;
using AttendanceMonitoring.Web.Modules.Attendance.Models;
using Xunit;

namespace AttendanceMonitoring.Tests.Attendance;

//evidence for FR05 tutor override, BR21 change history and NFR07
public class OverrideStatusTests
{
    private readonly AttendanceTestSetup _setup = new();

    private const string OpenMod1 = FakeAcademicStructureLookup.OpenSessionMod1;

    //makes it so that student1 starts with an Absent record made by tutor1 to test it
    public OverrideStatusTests()
    {
        var created = _setup.Service.RecordManually(
            "tutor1", "Tutor", OpenMod1, "student1", AttendanceStatus.Absent);

        Assert.True(created.Success); //the starting record must exist
    }

    private AttendanceRecord Stored() =>
        _setup.Storage.GetById(AttendanceRecord.BuildId(OpenMod1, "student1"))!;

    [Fact]
    public void Tutor_can_override_a_status_with_a_reason()
    {
        var result = _setup.Service.OverrideStatus(
            "tutor1", "Tutor", OpenMod1, "student1", AttendanceStatus.Present, "Arrived late");

        Assert.True(result.Success);

        var record = Stored();
        Assert.Equal(AttendanceStatus.Present, record.Status);

        //old value, the new value, who and why are all kept
        var change = Assert.Single(record.Corrections);
        Assert.Equal(AttendanceStatus.Absent, change.PreviousStatus);
        Assert.Equal(AttendanceStatus.Present, change.NewStatus);
        Assert.Equal("tutor1", change.ChangedByUserId);
        Assert.Equal("Arrived late", change.Reason);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void A_reason_is_required(string? reason)
    {
        var result = _setup.Service.OverrideStatus(
            "tutor1", "Tutor", OpenMod1, "student1", AttendanceStatus.Present, reason);

        Assert.False(result.Success);
        Assert.Contains("reason is required", result.Message);

        // Nothing changed.
        Assert.Equal(AttendanceStatus.Absent, Stored().Status);
        Assert.Empty(Stored().Corrections);
    }

    [Fact]
    public void A_reason_longer_than_500_characters_is_refused()
    {
        var result = _setup.Service.OverrideStatus(
            "tutor1", "Tutor", OpenMod1, "student1", AttendanceStatus.Present, new string('x', 501));

        Assert.False(result.Success);
        Assert.Contains("500 characters", result.Message);
        Assert.Empty(Stored().Corrections);
    }

    [Fact]
    public void Changing_to_the_same_status_is_refused()
    {
        var result = _setup.Service.OverrideStatus(
            "tutor1", "Tutor", OpenMod1, "student1", AttendanceStatus.Absent, "No change");

        Assert.False(result.Success);
        Assert.Contains("already has that status", result.Message);
        Assert.Empty(Stored().Corrections);
    }

    [Fact]
    public void Original_status_is_kept_after_two_changes()
    {
        _setup.Service.OverrideStatus(
            "tutor1", "Tutor", OpenMod1, "student1", AttendanceStatus.Present, "Arrived late");
        _setup.Service.OverrideStatus(
            "tutor1", "Tutor", OpenMod1, "student1", AttendanceStatus.AuthorisedAbsence, "Medical note received");

        var record = Stored();
        Assert.Equal(AttendanceStatus.AuthorisedAbsence, record.Status);
        Assert.Equal(2, record.Corrections.Count);

        // History in order: Absent -> Present, then Present -> AuthorisedAbsence.
        Assert.Equal(AttendanceStatus.Absent, record.Corrections[0].PreviousStatus);
        Assert.Equal(AttendanceStatus.Present, record.Corrections[0].NewStatus);
        Assert.Equal(AttendanceStatus.Present, record.Corrections[1].PreviousStatus);
        Assert.Equal(AttendanceStatus.AuthorisedAbsence, record.Corrections[1].NewStatus);
    }

    [Fact]
    public void History_reports_the_original_status_and_every_change()
    {
        _setup.Service.OverrideStatus(
            "tutor1", "Tutor", OpenMod1, "student1", AttendanceStatus.Present, "Arrived late");
        _setup.Service.OverrideStatus(
            "tutor1", "Tutor", OpenMod1, "student1", AttendanceStatus.AuthorisedAbsence, "Medical note received");

        var history = _setup.Service.GetHistory("tutor1", "Tutor", OpenMod1, "student1");

        Assert.NotNull(history);
        Assert.Equal(AttendanceStatus.Absent, history!.OriginalStatus);
        Assert.Equal(AttendanceStatus.AuthorisedAbsence, history.CurrentStatus);
        Assert.Equal(2, history.Corrections.Count);
        Assert.Equal("Aisha Khan", history.StudentName);
    }

    [Fact]
    public void Tutor_of_a_different_module_cannot_override()
    {
        //NFR07 scope rule
        var result = _setup.Service.OverrideStatus(
            "tutor2", "Tutor", OpenMod1, "student1", AttendanceStatus.Present, "Not my module");

        Assert.False(result.Success);
        Assert.Contains("permission", result.Message);
        Assert.Equal(AttendanceStatus.Absent, Stored().Status);
        Assert.Empty(Stored().Corrections);
    }

    [Fact]
    public void Student_cannot_override()
    {
        //NFR07 role rule
        var result = _setup.Service.OverrideStatus(
            "student1", "Student", OpenMod1, "student1", AttendanceStatus.Present, "Changing my own record");

        Assert.False(result.Success);
        Assert.Contains("permission", result.Message);
        Assert.Equal(AttendanceStatus.Absent, Stored().Status);
    }

    [Fact]
    public void Override_with_no_existing_record_is_refused()
    {
        //student2 is enrolled on mod1 but has no record
        var result = _setup.Service.OverrideStatus(
            "tutor1", "Tutor", OpenMod1, "student2", AttendanceStatus.Present, "Test");

        Assert.False(result.Success);
        Assert.Contains("no record", result.Message);
    }

    [Fact]
    public void A_status_that_is_not_allowed_is_refused()
    {
        var result = _setup.Service.OverrideStatus(
            "tutor1", "Tutor", OpenMod1, "student1", (AttendanceStatus)99, "Test");

        Assert.False(result.Success);
        Assert.Contains("not an allowed status", result.Message);
        Assert.Equal(AttendanceStatus.Absent, Stored().Status);
    }

    [Fact]
    public void Tutor_of_a_different_module_cannot_view_the_history()
    {
        var history = _setup.Service.GetHistory("tutor2", "Tutor", OpenMod1, "student1");

        Assert.Null(history);
    }

    [Fact]
    public void Unknown_session_is_refused()
    {
        var result = _setup.Service.OverrideStatus(
            "tutor1", "Tutor", "no-such-session", "student1", AttendanceStatus.Present, "Test");

        Assert.False(result.Success);
        Assert.Contains("does not exist", result.Message);
    }
}