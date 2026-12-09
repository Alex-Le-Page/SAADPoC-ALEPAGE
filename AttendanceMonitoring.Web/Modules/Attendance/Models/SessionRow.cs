using AttendanceMonitoring.Web.Modules.AcademicStructure.Contracts;

namespace AttendanceMonitoring.Web.Modules.Attendance.Models;

//one line on the "Register attendance" page
public class SessionRow
{
    public SessionSummary Session { get; set; } = null!;
    public bool IsOpen { get; set; }
    public bool AlreadyRegistered { get; set; }
}