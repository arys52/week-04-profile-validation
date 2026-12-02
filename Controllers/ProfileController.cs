using Microsoft.AspNetCore.Mvc;
using ProfileValidation.Models;

namespace ProfileValidation.Controllers;

public sealed class ProfileController : Controller
{
    [HttpGet]
    public IActionResult Index() => View(new ProfileForm());

    [HttpPost]
    public IActionResult Index(ProfileForm form)
    {
        if (!ModelState.IsValid)
            return View(form);

        var summary = new ProfileSummary(form.FirstName.Trim(), form.LastName.Trim(), form.Email.Trim(), form.Age);
        return View("Submitted", summary);
    }
}