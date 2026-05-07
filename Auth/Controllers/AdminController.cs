using Microsoft.AspNetCore.Mvc;

namespace Auth.Controllers;

public class AdminController: Controller
{
    public IActionResult AdminDashboard()
    {
        return View();
    }
}