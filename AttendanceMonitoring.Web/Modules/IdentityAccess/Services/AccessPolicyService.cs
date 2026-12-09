using AttendanceMonitoring.Web.Modules.IdentityAccess.Contracts;
using AttendanceMonitoring.Web.Modules.IdentityAccess.Models;

namespace AttendanceMonitoring.Web.Modules.IdentityAccess.Services;

public class AccessPolicyService : IAccessPolicy
{
    public bool CanManageModuleAttendance(string userId, string role, string moduleTutorId) =>
        role == Role.Tutor.ToString() && userId == moduleTutorId;
}