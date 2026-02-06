using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicRBAC.Pages;

[Authorize(Roles = "Doctor")]
public class AppointmentsModel : PageModel
{
    public void OnGet()
    {
    }
}
