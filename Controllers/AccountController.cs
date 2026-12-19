using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RohithsFoodHub.Data;
using RohithsFoodHub.Models;
using RohithsFoodHub.Models.ViewModels;
using RohithsFoodHub.Services;

namespace RohithsFoodHub.Controllers;

public class AccountController : Controller
{
    private readonly AppDbContext _db;
    private readonly AuthService _auth;

    public AccountController(AppDbContext db, AuthService auth)
    {
        _db = db;
        _auth = auth;
    }

    [HttpGet]
    public IActionResult Register() => User.Identity.IsAuthenticated ? RedirectToAction("Index", "Home") : View(new RegisterVM());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterVM vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var email = vm.Email.Trim().ToLowerInvariant();
        if (await _db.Users.AnyAsync(u => u.Email == email))
        {
            ModelState.AddModelError("Email", "This email is already registered. Try logging in.");
            return View(vm);
        }

        var user = new AppUser
        {
            FullName = vm.FullName.Trim(), Email = email, Phone = vm.Phone,
            Address = vm.Address.Trim(), PasswordHash = _auth.Hash(vm.Password), Role = "Customer"
        };

        try
        {
            _db.Users.Add(user);                                   // INSERT
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("", "We could not create your account. Please try again.");
            return View(vm);
        }

        await _auth.SignInAsync(HttpContext, user, false);
        TempData["Success"] = "Welcome to Rohith's Food Hub!";
        return RedirectToAction("Index", "Menu");
    }

    [HttpGet]
    public IActionResult Login(string returnUrl = null)
    {
        if (User.Identity.IsAuthenticated) return RedirectToAction("Index", "Home");
        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginVM());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginVM vm, string returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid) return View(vm);

        var email = vm.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);   // SELECT

        // Same message for "no such user" and "wrong password" so attackers learn nothing.
        if (user == null || !_auth.Verify(user, vm.Password))
        {
            ModelState.AddModelError("", "Incorrect email or password.");
            return View(vm);
        }

        await _auth.SignInAsync(HttpContext, user, vm.RememberMe);

        if (user.Role == "Admin") return RedirectToAction("Index", "Admin");
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)) return Redirect(returnUrl);
        return RedirectToAction("Index", "Home");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Home");
    }

    [Authorize, HttpGet]
    public async Task<IActionResult> Profile()
    {
        var u = await _db.Users.FindAsync(User.GetUserId());
        if (u == null) return NotFound();
        return View(new ProfileVM { FullName = u.FullName, Email = u.Email, Phone = u.Phone, Address = u.Address });
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(ProfileVM vm)
    {
        var u = await _db.Users.FindAsync(User.GetUserId());
        if (u == null) return NotFound();
        vm.Email = u.Email;

        if (!string.IsNullOrEmpty(vm.NewPassword) && (string.IsNullOrEmpty(vm.CurrentPassword) || !_auth.Verify(u, vm.CurrentPassword)))
            ModelState.AddModelError("CurrentPassword", "Enter your current password to set a new one.");
        if (!ModelState.IsValid) return View(vm);

        u.FullName = vm.FullName.Trim();                          // UPDATE
        u.Phone = vm.Phone;
        u.Address = vm.Address.Trim();
        if (!string.IsNullOrEmpty(vm.NewPassword)) u.PasswordHash = _auth.Hash(vm.NewPassword);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("", "We could not save your profile. Please try again.");
            return View(vm);
        }

        await _auth.SignInAsync(HttpContext, u, true);            // refresh the name shown in the navbar
        TempData["Success"] = "Profile updated.";
        return RedirectToAction(nameof(Profile));
    }

    public IActionResult AccessDenied() => View();
}
