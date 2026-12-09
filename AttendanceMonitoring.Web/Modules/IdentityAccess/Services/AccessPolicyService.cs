using AttendanceMonitoring.Web.Modules.AcademicStructure.Contracts;
using AttendanceMonitoring.Web.Modules.IdentityAccess.Contracts;
using AttendanceMonitoring.Web.Modules.IdentityAccess.Models;

namespace AttendanceMonitoring.Web.Modules.IdentityAccess.Services;

public class AccessPolicyService : IAccessPolicy
{
    //the scope rule needs to know who teaches a module, so this module
    //asks Academic Structure through its contract
    private readonly IAcademicStructureLookup _academic;

    public AccessPolicyService(IAcademicStructureLookup academic)
    {
        _academic = academic;
    }

    public bool CanManageModuleAttendance(string userId, string role, string moduleId)
    {
        //this is a role rule that says only tutors can manage attendance
        if (role != Role.Tutor.ToString())
            return false;

        //scope rule, only for modules they teach
        var module = _academic.GetModule(moduleId);
        return module != null && module.TutorId == userId;
    }
}