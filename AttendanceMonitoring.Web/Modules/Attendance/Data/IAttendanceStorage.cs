using AttendanceMonitoring.Web.Modules.Attendance.Models;

namespace AttendanceMonitoring.Web.Modules.Attendance.Data;

//what the Attendance service needs from storage but the real implementation uses MongoDB the unit tests 
//just use the in memory vers
public interface IAttendanceStorage
{
    AttendanceRecord? GetById(string id);
    List<AttendanceRecord> GetByStudent(string studentId);
    List<AttendanceRecord> GetBySession(string sessionId);

    //returns false without saving if a record for the same session
    //and student already exists
    bool TryInsert(AttendanceRecord record);

    //replaces existing record, used by overrides
    void Replace(AttendanceRecord record);
}