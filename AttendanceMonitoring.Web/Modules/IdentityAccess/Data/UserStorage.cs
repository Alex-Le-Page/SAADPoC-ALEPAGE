using AttendanceMonitoring.Web.Modules.IdentityAccess.Models;
using MongoDB.Driver;

namespace AttendanceMonitoring.Web.Modules.IdentityAccess.Data;

public class UserStorage
{
    private readonly IMongoCollection<AppUser> _users;

    public UserStorage(IMongoDatabase database)
    {
        _users = database.GetCollection<AppUser>("users");
    }

    public List<AppUser> GetAll() => _users.Find(_ => true).ToList();

    public AppUser? GetById(string id) => _users.Find(u => u.Id == id).FirstOrDefault();

    public long Count() => _users.CountDocuments(_ => true);

    public void InsertMany(IEnumerable<AppUser> users) => _users.InsertMany(users);
} 