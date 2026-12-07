using System.Security.Claims;
using AttendanceMonitoring.Web.Modules.IdentityAccess.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceMonitoring.Web.Modules.IdentityAccess.Controllers;

//mock login
public class AccountController : Controller
{
    private readonly UserStorage _users; //module reads users through own storage class

    public AccountController(UserStorage users)
    {
        _users = users;
    }

    //gets account/login
    //shows login page
    [HttpGet]
    //pass in the seeded users so we can view them in drop down
    public IActionResult Login() => View(_users.GetAll());

    //use httppost to post the data
    [HttpPost, ValidateAntiForgeryToken] //the validate anti forgery token blocks any
                                         //forged submissions from other websites
    public async Task<IActionResult> Login(string userId)
    {
        // looks the user up in the database
        var user = _users.GetById(userId);

        //if no matches they go to the login page with a message
        if (user == null)
        {
            TempData["Error"] = "Please choose a user.";
            return RedirectToAction(nameof(Login));
        }

        //claims are facts about the user that are stored in the
        //cookie. It can include who they are, their name and what their role is
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Name, user.Name),
            new(ClaimTypes.Role, user.Role.ToString())
        };

        //give the claims a variable called identity for the cookies
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        //start the cookie session, now the browser will send the
        //cookie with every request, so that the user stays signed in
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));

        //redirect user to the home page after signing in
        return RedirectToAction("Index", "Home");
    }

    // POST /Account/Logout
    //deletes the cookie session and returns to the login page
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

   
    //this is shown when a signed-in user tries a page their role does not
    // allow them to access, (path is set in Program.cs (AccessDeniedPath))
    public IActionResult AccessDenied() => View();

}