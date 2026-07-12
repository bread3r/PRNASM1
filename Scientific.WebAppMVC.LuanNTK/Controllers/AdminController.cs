using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Scientific.WebAppMVC.LuanNTK.Authorization;

namespace Scientific.WebAppMVC.LuanNTK.Controllers
{
    [Authorize(Policy = AppPolicies.AdminOnly)]
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
