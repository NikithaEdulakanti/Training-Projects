using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace HospitalBedManagement.Controllers
{
    [AllowAnonymous] // Allow entry point, auth can be handled on specific actions if needed
    public class PortalController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
