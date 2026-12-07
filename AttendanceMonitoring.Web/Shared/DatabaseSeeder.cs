using AttendanceMonitoring.Web.Modules.IdentityAccess.Data;
using AttendanceMonitoring.Web.Modules.IdentityAccess.Models;

namespace AttendanceMonitoring.Web.Shared;

public class DatabaseSeeder
{
    private readonly UserStorage _users;

    public DatabaseSeeder(UserStorage users)
    {
        _users = users;
    }

    public void Seed()
    {
        if (_users.Count() > 0) return; // already seeded, do nothing

        _users.InsertMany(new[]
        {
            new AppUser { Id = "admin1",   Name = "Ada Admin",    Role = Role.Administrator },
            new AppUser { Id = "tutor1",   Name = "Dr Sam Taylor", Role = Role.Tutor },
            new AppUser { Id = "tutor2",   Name = "Dr Priya Shah", Role = Role.Tutor },
            new AppUser { Id = "student1", Name = "Aisha Khan",   Role = Role.Student },
            new AppUser { Id = "student2", Name = "Ben Carter",   Role = Role.Student },
            new AppUser { Id = "student3", Name = "Chloe Evans",  Role = Role.Student },
            new AppUser { Id = "student4", Name = "Dan Moore",    Role = Role.Student },
            new AppUser { Id = "student5", Name = "Eve Walker",   Role = Role.Student }
        });
    }
}