using Auth.Dto;
using Auth.Helper;
using Auth.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Auth.Controllers;

public class AccountController(AppDbContext db): Controller
{
    public AppDbContext db = db;
    public IActionResult Register()=>  View();

    [HttpPost]
    public IActionResult Register(CreateUserDto dto)
    {
        if (!ModelState.IsValid)
        {
            return View(dto);
        }

        var user = new User
        {
            UserName = dto.UserName,
            HashPassword = PasswordHelper.HashPassword(dto.HashPassword),
            Roles = dto.Roles,
        };
        db.Users.Add(user);
        db.SaveChanges();
        
        return RedirectToAction(nameof(Login));
    }
    
    
    public IActionResult Login()=>  View();

    [HttpPost]
    public IActionResult Login(LoginDto Dto)
    {
       var user =  db.Users.FirstOrDefault(data => data.UserName == Dto.UserName);
       if (user != null && PasswordHelper.VerifyPassword(user.HashPassword, Dto.Password))
       {
           if (user.Roles == "Admin")
           {
               return RedirectToAction("AdminDashboard", "Admin");
           } else if (user.Roles == "Admin")
           {
               return RedirectToAction("UserDashboard", "User");
           }
       }
       
       ViewBag.Error = "Invalid login attempt";
       
        return RedirectToAction(nameof(Login));
    }
    
}