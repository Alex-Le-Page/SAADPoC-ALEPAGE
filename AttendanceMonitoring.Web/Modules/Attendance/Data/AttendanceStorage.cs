using AttendanceMonitoring.Web.Modules.Attendance.Models;
using MongoDB.Driver;

namespace AttendanceMonitoring.Web.Modules.Attendance.Data;

//this is the only class that reads and writes the attendance records collection
public class AttendanceStorage : IAttendanceStorage
{
    private readonly IMongoCollection<AttendanceRecord> _records;

    public AttendanceStorage(IMongoDatabase database)
    {
        _records = database.GetCollection<AttendanceRecord>("attendanceRecords");
    }

    public AttendanceRecord? GetById(string id) =>
        _records.Find(r => r.Id == id).FirstOrDefault();

    public List<AttendanceRecord> GetByStudent(string studentId) =>
        _records.Find(r => r.StudentId == studentId).ToList();

    //this saves a new record. It returns false, without saving, if a record for the same session and student 
    // already exists
    public bool TryInsert(AttendanceRecord record)
    {
        try
        {
            _records.InsertOne(record);
            return true;
        }
        catch (MongoWriteException ex) when (ex.WriteError.Category == ServerErrorCategory.DuplicateKey)
        {
            return false;
        }
    }

    public List<AttendanceRecord> GetBySession(string sessionId) =>
    _records.Find(r => r.SessionId == sessionId).ToList();

    // this replaces an existing record and is used by overrides
    public void Replace(AttendanceRecord record) =>
        _records.ReplaceOne(r => r.Id == record.Id, record);
}