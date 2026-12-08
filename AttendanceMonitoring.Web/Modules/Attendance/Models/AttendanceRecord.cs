using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AttendanceMonitoring.Web.Modules.Attendance.Models;

//one student's attendance at one session
public class AttendanceRecord
{
    //the id combines session and student so there can only ever be one record per student per session 
    //if there is another try to insert same pair its rejected by MongoDB
    [BsonId]
    public string Id { get; set; } = "";

    public string SessionId { get; set; } = "";

    public string ModuleId { get; set; } = "";

    public string StudentId { get; set; } = "";

    [BsonRepresentation(BsonType.String)]
    public AttendanceStatus Status { get; set; }

    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime RecordedAtUtc { get; set; }

    //who created it, student or tutor
    public string RecordedByUserId { get; set; } = "";

    //change history, stored inside same document 
    public List<AttendanceCorrection> Corrections { get; set; } = new();

    public static string BuildId(string sessionId, string studentId) =>
        $"{sessionId}_{studentId}";
}