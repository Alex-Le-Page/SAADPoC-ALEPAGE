using System.Security.Claims;
using AttendanceMonitoring.Web.Modules.Attendance.Models;
using AttendanceMonitoring.Web.Modules.Attendance.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceMonitoring.Web.Modules.Attendance.Controllers;

//only tutors can use these pages 
//service checks that the tutor teaches the module 
[Authorize(Roles = "Tutor")]
public class TutorAttendanceController : Controller
{
    private readonly AttendanceService _service;

    public TutorAttendanceController(AttendanceService service)
    {
        _service = service;
    }

    //the user's id and role are from the cookie not form
    private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    private string CurrentRole => User.FindFirstValue(ClaimTypes.Role)!;

    //gets this tutors sessions
    [HttpGet]
    public IActionResult Sessions() => View(_service.GetTutorSessions(CurrentUserId));

    //gets one session students.
    [HttpGet]
    public IActionResult Manage(string sessionId)
    {
        var view = _service.GetSessionRegister(CurrentUserId, CurrentRole, sessionId);

        //Null means the session is missing or not this tutors and will show "Access denied"
        if (view == null) return Forbid();

        return View(view);
    }

    //record a students status
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Record(string sessionId, string studentId, AttendanceStatus status)
    {
        //a status that cant be read cant become "Present"
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "That is not an allowed status.";
            return RedirectToAction(nameof(Manage), new { sessionId });
        }

        var result = _service.RecordManually(CurrentUserId, CurrentRole, sessionId, studentId, status);

        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Manage), new { sessionId });
    }

    //get /TutorAttendance/History aka the change history for one students record
    [HttpGet]
    public IActionResult History(string sessionId, string studentId)
    {
        var view = _service.GetHistory(CurrentUserId, CurrentRole, sessionId, studentId);

        //if no such record or not this tutor's module show "Access denied"
        if (view == null) return Forbid();

        return View(view);
    }

    // POST /TutorAttendance/ChangeStatus for override.
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult ChangeStatus(string sessionId, string studentId, AttendanceStatus newStatus, string? reason)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "That is not an allowed status.";
            return RedirectToAction(nameof(Manage), new { sessionId });
        }

        var result = _service.OverrideStatus(CurrentUserId, CurrentRole, sessionId, studentId, newStatus, reason);

        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Manage), new { sessionId });
    }
}