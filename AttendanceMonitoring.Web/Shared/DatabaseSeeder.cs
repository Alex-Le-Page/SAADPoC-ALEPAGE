using AttendanceMonitoring.Web.Modules.AcademicStructure.Data;
using AttendanceMonitoring.Web.Modules.AcademicStructure.Models;
using AttendanceMonitoring.Web.Modules.IdentityAccess.Data;
using AttendanceMonitoring.Web.Modules.IdentityAccess.Models;

namespace AttendanceMonitoring.Web.Shared;

//loads fake starting data so the proof of concept can be demod
//in the full system this reference data would be coming from the university's
//systems through the import
public class DatabaseSeeder
{
    private readonly UserStorage _users;
    private readonly AcademicStructureStorage _academic;

    public DatabaseSeeder(UserStorage users, AcademicStructureStorage academic)
    {
        _users = users;
        _academic = academic;
    }

    public void Seed()
    {
        SeedUsers();
        SeedModulesAndEnrolments();
        SeedSessions();
    }

    private void SeedUsers()
    {
        if (_users.Count() > 0) return; //already seeded so do nothing

        _users.InsertMany(new[]
        {
            new AppUser { Id = "admin1",   Name = "Ada Admin",     Role = Role.Administrator },
            new AppUser { Id = "tutor1",   Name = "Dr Sam Taylor", Role = Role.Tutor },
            new AppUser { Id = "tutor2",   Name = "Dr Priya Shah", Role = Role.Tutor },
            new AppUser { Id = "student1", Name = "Aisha Khan",    Role = Role.Student },
            new AppUser { Id = "student2", Name = "Ben Carter",    Role = Role.Student },
            new AppUser { Id = "student3", Name = "Chloe Evans",   Role = Role.Student },
            new AppUser { Id = "student4", Name = "Dan Moore",     Role = Role.Student },
            new AppUser { Id = "student5", Name = "Eve Walker",    Role = Role.Student }
        });
    }

    private void SeedModulesAndEnrolments()
    {
        if (_academic.CountModules() > 0) return; //already seeded

        _academic.InsertModules(new[]
        {
            new CourseModule { Id = "mod1", Code = "SAAD101", Title = "Software Architecture and Design", TutorId = "tutor1" },
            new CourseModule { Id = "mod2", Code = "DBS102",  Title = "Database Systems",                 TutorId = "tutor2" }
        });

        //I put student1 is on module 1, student2 and student3 on both,
        //student4 on mod2, student5 on neither to help with access testing
        _academic.InsertEnrolments(new[]
        {
            new Enrolment { Id = "student1-mod1", StudentId = "student1", ModuleId = "mod1" },
            new Enrolment { Id = "student2-mod1", StudentId = "student2", ModuleId = "mod1" },
            new Enrolment { Id = "student3-mod1", StudentId = "student3", ModuleId = "mod1" },
            new Enrolment { Id = "student2-mod2", StudentId = "student2", ModuleId = "mod2" },
            new Enrolment { Id = "student3-mod2", StudentId = "student3", ModuleId = "mod2" },
            new Enrolment { Id = "student4-mod2", StudentId = "student4", ModuleId = "mod2" }
        });
    }

    //sessions are refreshed on every start-up so there is always a session that is open "right now" for the demo.
    //the ids stay the same so that attendance records saved earlier still match
    private void SeedSessions()
    {
        var now = DateTime.UtcNow;

        _academic.UpsertSession(new Session
        {
            Id = "sess-open-mod1", ModuleId = "mod1", Title = "Lecture (live now)",
            StartTimeUtc = now.AddMinutes(-10), EndTimeUtc = now.AddMinutes(110)
        });
        _academic.UpsertSession(new Session
        {
            Id = "sess-open-mod2", ModuleId = "mod2", Title = "Seminar (live now)",
            StartTimeUtc = now.AddMinutes(-10), EndTimeUtc = now.AddMinutes(50)
        });
        _academic.UpsertSession(new Session
        {
            Id = "sess-next-mod1", ModuleId = "mod1", Title = "Lab (tomorrow)",
            StartTimeUtc = now.AddDays(1), EndTimeUtc = now.AddDays(1).AddHours(2)
        });
        _academic.UpsertSession(new Session
        {
            Id = "sess-past-mod1", ModuleId = "mod1", Title = "Lecture (last week)",
            StartTimeUtc = now.AddDays(-7), EndTimeUtc = now.AddDays(-7).AddHours(2)
        });
    }
}