using System.Security.Claims;
using AttendanceMonitoring.Web.Modules.Attendance.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceMonitoring.Web.Modules.Attendance.Controllers;

//only users signed in with the Student role can use these pages
[Authorize(Roles = "Student")]
public class AttendanceController : Controller
{
    private readonly AttendanceService _service;

    public AttendanceController(AttendanceService service)
    {
        _service = service;
    }

    //get /Attendance/Register, this list the student's sessions
    [HttpGet]
    public IActionResult Register()
    {
        var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        return View(_service.GetSessionRows(studentId));
    }

    //post /Attendance/Register, when student clicks "Register attendance"
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Register(string sessionId)
    {
        // The student id comes from the signed-in cookie, never from the form,
        // so a student can only ever register themselves.
        var studentId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        var result = _service.RegisterOwnAttendance(studentId, sessionId);

        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Register));
    }
}