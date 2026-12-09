using AttendanceMonitoring.Web.Modules.AcademicStructure.Contracts;

namespace AttendanceMonitoring.Web.Modules.Attendance.Models;

//this holds everyhting "Attendance history" page shows for
//one student at one session
public class StudentHistoryView
{
    public string StudentName { get; set; } = "";
    public SessionSummary Session { get; set; } = null!;

    //this shows how the record started before any correction
    public AttendanceStatus OriginalStatus { get; set; }
    public string RecordedByUserId { get; set; } = "";
    public DateTime RecordedAtUtc { get; set; }

    public AttendanceStatus CurrentStatus { get; set; }
    public List<AttendanceCorrection> Corrections { get; set; } = new();
}