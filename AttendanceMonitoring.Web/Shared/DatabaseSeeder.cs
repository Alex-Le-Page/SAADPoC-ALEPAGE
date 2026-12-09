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
        //Upserts is built in and just means its safe on every start-up, and changes to the seed apply
        //automatically without wiping the database
        _academic.UpsertModule(new CourseModule { Id = "mod1", Code = "SAAD101", Title = "Software Architecture and Design", TutorId = "tutor1" });
        _academic.UpsertModule(new CourseModule { Id = "mod2", Code = "DBS102", Title = "Database Systems", TutorId = "tutor2" });

        //I put student1 is on module 1, student2 and student3 on both,
        //student4 on mod2, student5 on neither to help with access testing
        Enrol("student1", "Aisha Khan", "mod1");
        Enrol("student2", "Ben Carter", "mod1");
        Enrol("student3", "Chloe Evans", "mod1");
        Enrol("student2", "Ben Carter", "mod2");
        Enrol("student3", "Chloe Evans", "mod2");
        Enrol("student4", "Dan Moore", "mod2");
    }

    private void Enrol(string studentId, string studentName, string moduleId) =>
        _academic.UpsertEnrolment(new Enrolment
        {
            Id = $"{studentId}-{moduleId}",
            StudentId = studentId,
            StudentName = studentName,
            ModuleId = moduleId
        });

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