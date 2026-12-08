using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AttendanceMonitoring.Web.Modules.Attendance.Models;

//one entry in a record's change history - FR05, BR21
//a correction never overwrites history it just adds a new entry
public class AttendanceCorrection
{
    [BsonRepresentation(BsonType.String)]
    public AttendanceStatus PreviousStatus { get; set; }

    [BsonRepresentation(BsonType.String)]
    public AttendanceStatus NewStatus { get; set; }

    public string ChangedByUserId { get; set; } = "";

    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime ChangedAtUtc { get; set; }

    public string Reason { get; set; } = "";
}