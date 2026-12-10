using AttendanceMonitoring.Tests.Fakes;
using AttendanceMonitoring.Web.Modules.Attendance.Services;
using AttendanceMonitoring.Web.Modules.IdentityAccess.Services;

namespace AttendanceMonitoring.Tests.Attendance;

//builds real AttendanceService connected to the in memory fakes
//access policy is real one so the tests check the actual rules
public class AttendanceTestSetup
{
    public FakeAttendanceStorage Storage { get; } = new();
    public FakeAcademicStructureLookup Academic { get; } = new();
    public AttendanceService Service { get; }

    public AttendanceTestSetup()
    {
        Service = new AttendanceService(Storage, Academic, new AccessPolicyService());
    }
}