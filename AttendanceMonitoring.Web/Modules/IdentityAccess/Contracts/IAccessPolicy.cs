namespace AttendanceMonitoring.Web.Modules.IdentityAccess.Contracts;

//contract 1 in identity access, the access rules other modules ask about
//the other modules never decide permissions themselves they have to check here.
public interface IAccessPolicy
{
    //role rule plus academic-scope rule
    //true only if this user is a tutor AND teaches this module
    bool CanManageModuleAttendance(string userId, string role, string moduleId);
}