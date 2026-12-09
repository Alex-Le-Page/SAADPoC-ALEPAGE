using MongoDB.Bson.Serialization.Attributes;

namespace AttendanceMonitoring.Web.Modules.AcademicStructure.Models;

//one timetabled class like a lecture or a lab for a module
public class Session
{
    [BsonId]
    public string Id { get; set; } = "";

    public string ModuleId { get; set; } = "";

    public string Title { get; set; } = "";

    //i stored times in UTC so they do not depend on the time zone just incase
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime StartTimeUtc { get; set; }

    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime EndTimeUtc { get; set; }
}