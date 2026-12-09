using MongoDB.Bson.Serialization.Attributes;

namespace AttendanceMonitoring.Web.Modules.AcademicStructure.Models;

//this is a university module that students enrol on
public class CourseModule
{
    [BsonId]
    public string Id { get; set; } = "";

    public string Code { get; set; } = "";

    public string Title { get; set; } = "";

    //the tutor who teaches it 
    //a tutor can only manage attendance for modules they teach
    public string TutorId { get; set; } = "";
}