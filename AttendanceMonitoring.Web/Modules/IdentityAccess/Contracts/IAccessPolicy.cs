namespace AttendanceMonitoring.Web.Modules.IdentityAccess.Contracts;

//contract 1 in identity access, the access rules other modules ask about
//the caller supplies the facts such as who teaches the module
//and this contract decides, it doesnt depend on any other other module.
public interface IAccessPolicy
{
    //returns true only if the user is a tutor AND is the tutor of this module
    bool CanManageModuleAttendance(string userId, string role, string moduleTutorId);
}