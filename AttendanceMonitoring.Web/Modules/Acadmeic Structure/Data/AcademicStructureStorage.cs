using AttendanceMonitoring.Web.Modules.AcademicStructure.Models;
using MongoDB.Driver;

namespace AttendanceMonitoring.Web.Modules.AcademicStructure.Data;

// class that reads and writes the Academic Structure collections,
// modules, sessions and enrolments 
// other modules dont touch these collections directly
public class AcademicStructureStorage
{
    private readonly IMongoCollection<CourseModule> _modules;
    private readonly IMongoCollection<Session> _sessions;
    private readonly IMongoCollection<Enrolment> _enrolments;

    public AcademicStructureStorage(IMongoDatabase database)
    {
        _modules = database.GetCollection<CourseModule>("modules");
        _sessions = database.GetCollection<Session>("sessions");
        _enrolments = database.GetCollection<Enrolment>("enrolments");
    }

    //Reading from db

    //finding module by id 
    public CourseModule? GetModuleById(string id) =>
        _modules.Find(m => m.Id == id).FirstOrDefault();

    //session by id
    public Session? GetSessionById(string id) =>
        _sessions.Find(s => s.Id == id).FirstOrDefault();

    //checks student enrolled on module
    public bool IsEnrolled(string studentId, string moduleId) =>
        _enrolments.CountDocuments(e => e.StudentId == studentId && e.ModuleId == moduleId) > 0;

    //the ids of every module the student is enrolled on
    public List<string> GetEnrolledModuleIds(string studentId) =>
        _enrolments.Find(e => e.StudentId == studentId)
                   .ToList()
                   .Select(e => e.ModuleId)
                   .ToList();

    //returns list of sessions belonging to any of the given modules sorted to earliest first
    public List<Session> GetSessionsForModules(IEnumerable<string> moduleIds) =>
        _sessions.Find(s => moduleIds.Contains(s.ModuleId))
                 .SortBy(s => s.StartTimeUtc)
                 .ToList();

    public long CountModules() => _modules.CountDocuments(_ => true);

    //writing to be used by the seeder

    public void InsertModules(IEnumerable<CourseModule> modules) => _modules.InsertMany(modules);

    public void InsertEnrolments(IEnumerable<Enrolment> enrolments) => _enrolments.InsertMany(enrolments);

    //Insert the session, or replace it if one with the same id exists
    public void UpsertSession(Session session) =>
        _sessions.ReplaceOne(s => s.Id == session.Id, session, new ReplaceOptions { IsUpsert = true });

    public List<string> GetModuleIdsTaughtBy(string tutorId) =>
    _modules.Find(m => m.TutorId == tutorId).ToList().Select(m => m.Id).ToList();

    public List<Enrolment> GetEnrolmentsForModule(string moduleId) =>
        _enrolments.Find(e => e.ModuleId == moduleId).SortBy(e => e.StudentName).ToList();

    public void UpsertModule(CourseModule module) =>
        _modules.ReplaceOne(m => m.Id == module.Id, module, new ReplaceOptions { IsUpsert = true });

    public void UpsertEnrolment(Enrolment enrolment) =>
        _enrolments.ReplaceOne(e => e.Id == enrolment.Id, enrolment, new ReplaceOptions { IsUpsert = true });
}