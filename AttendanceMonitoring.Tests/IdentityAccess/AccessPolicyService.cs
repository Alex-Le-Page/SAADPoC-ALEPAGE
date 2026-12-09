using AttendanceMonitoring.Web.Modules.IdentityAccess.Services;
using Xunit;

namespace AttendanceMonitoring.Tests.IdentityAccess;

//evidence for NFR07 role-aware access which is the the tutor-scope rule
public class AccessPolicyServiceTests
{
    private readonly AccessPolicyService _policy = new();

    //Arguments are: userId, role, moduleTutorId

    [Fact]
    public void Tutor_of_the_module_is_allowed()
    {
        // Act
        var allowed = _policy.CanManageModuleAttendance("tutor1", "Tutor", "tutor1");

        // Assert
        Assert.True(allowed);
    }

    [Fact]
    public void Tutor_of_a_different_module_is_refused()
    {
        //tutor1 asks about module taught by tutor2
        var allowed = _policy.CanManageModuleAttendance("tutor1", "Tutor", "tutor2");

        Assert.False(allowed);
    }

    [Fact]
    public void Student_is_refused_even_if_the_ids_match()
    {
        //wrong role, the role rule fails before the scope rule matters
        var allowed = _policy.CanManageModuleAttendance("student1", "Student", "student1");

        Assert.False(allowed);
    }

    [Fact]
    public void Administrator_is_refused()
    {
        var allowed = _policy.CanManageModuleAttendance("admin1", "Administrator", "tutor1");

        Assert.False(allowed);
    }
}