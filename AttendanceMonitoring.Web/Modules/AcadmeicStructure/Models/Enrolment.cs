using MongoDB.Bson.Serialization.Attributes;

namespace AttendanceMonitoring.Web.Modules.AcademicStructure.Models;

//record that student is enrolled on a module
public class Enrolment
{
    [BsonId]
    public string Id { get; set; } = "";

    public string StudentId { get; set; } = "";

    public string ModuleId { get; set; } = "";

    public string StudentName { get; set; } = "";
}