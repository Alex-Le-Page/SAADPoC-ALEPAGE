using AttendanceMonitoring.Web.Modules.Attendance.Data;
using AttendanceMonitoring.Web.Modules.Attendance.Models;

namespace AttendanceMonitoring.Tests.Fakes;

//in memory stand in for the MongoDB storage just used for testing
public class FakeAttendanceStorage : IAttendanceStorage
{
    private readonly Dictionary<string, AttendanceRecord> _records = new();

    public AttendanceRecord? GetById(string id) => _records.GetValueOrDefault(id);

    public List<AttendanceRecord> GetByStudent(string studentId) =>
        _records.Values.Where(r => r.StudentId == studentId).ToList();

    public List<AttendanceRecord> GetBySession(string sessionId) =>
        _records.Values.Where(r => r.SessionId == sessionId).ToList();

    //like the real one it refuses a second record with the same id
    public bool TryInsert(AttendanceRecord record) => _records.TryAdd(record.Id, record);

    public void Replace(AttendanceRecord record) => _records[record.Id] = record;
}