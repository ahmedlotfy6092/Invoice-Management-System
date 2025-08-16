using ITRootsTask.Services;
using ITRootsTask.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Localization;
using System.Globalization;
using ITRootsTask.Repositories;

namespace ITRootsTask.Controllers;
public class AccountController : Controller
{

   
    private readonly AccountService _accountService;
    private IUserRepository _userRepo;

    public AccountController(AccountService accountService, IUserRepository userRepo)
    {
        _accountService = accountService;
        _userRepo = userRepo;
    }


    // This action is used to redirect users to the landing page or the index page based on authentication status
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }


    // This action is used to display the registration page for new users
    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    // This action is used to display the account verification page after registration
    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var captchaToken = Request.Form["g-recaptcha-response"];
        var (success, error) = await _accountService.LoginAsync(model, captchaToken);

        if (!success)
        {
            ModelState.AddModelError("", error);
            return View(model);
        }

        return RedirectToAction("Index", "Invoices");
    }

    // This action is used to register a new user account
    [HttpPost]
    public IActionResult Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = _accountService.RegisterUser(model, out string verifyUrl);

        if (!result.Success)
        {
            ModelState.AddModelError("Username", result.ErrorMessage);
            return View(model);
        }

        TempData["SuccessMessage"] = "Account created. Please verify your email later.";
        return RedirectToAction("Login");
    }


    // This action is used to verify the user's account after registration
    [HttpGet]
    public IActionResult Verify(string email, string token)
    {
        if (string.IsNullOrEmpty(email))
            return BadRequest("Invalid email.");

        var user = _userRepo.GetUserByEmail(email);
        if (user == null)
            return NotFound("User not found.");

        if (user.IsVerified == true)
            return View("AlreadyVerified");

        // In a production environment, you should validate the token here
        // For now, we're just marking the user as verified
        _userRepo.MarkUserAsVerified(email);

        ViewBag.Message = "Account Verified Successfully!";
        return View("Verified");
    }


    // This action is used to log out the user from the application
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await _accountService.LogoutAsync();
        return RedirectToAction("Login");
    }

    [HttpPost]
    public IActionResult SetLanguage(string culture, string returnUrl)
    {
        Response.Cookies.Append(
            CookieRequestCultureProvider.DefaultCookieName,
            CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
            new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1) }
        );
        return LocalRedirect(returnUrl ?? "/");
    }
}
