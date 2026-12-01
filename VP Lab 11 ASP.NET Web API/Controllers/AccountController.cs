using Microsoft.AspNetCore.Mvc;

namespace VP_lab_11_MVP_WEB_API.Controllers
{
    
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username,string password)
        {
            if (username == "admin" && password == "1234")
            {
                return Content("Login Successful!");
            }

            ViewBag.Message = "Invalid username or password!";
            return View();
        }
    }
}
