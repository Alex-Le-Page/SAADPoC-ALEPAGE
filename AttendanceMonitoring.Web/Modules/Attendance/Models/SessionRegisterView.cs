using AttendanceMonitoring.Web.Modules.AcademicStructure.Contracts;

namespace AttendanceMonitoring.Web.Modules.Attendance.Models;

//this holds everything the tutor's "Manage attendance" page shows for one session
public class SessionRegisterView
{
    public SessionSummary Session { get; set; } = null!;
    public List<StudentLine> Students { get; set; } = new();
}

//one student's line on that page and the status is null if nothing is recorded yet
public class StudentLine
{
    public string StudentId { get; set; } = "";
    public string StudentName { get; set; } = "";
    public AttendanceStatus? Status { get; set; }
    public int CorrectionCount { get; set; }
}