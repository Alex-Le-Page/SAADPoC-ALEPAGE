using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AttendanceMonitoring.Web.Modules.IdentityAccess.Models;

public class AppUser
{
    [BsonId]
    public string Id { get; set; } = "";

    public string Name { get; set; } = "";

    [BsonRepresentation(BsonType.String)]
    public Role Role { get; set; }
}