using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicRBAC.Pages;

[Authorize(Roles = "LabTech")]
public class LabOrdersModel : PageModel
{
    public void OnGet()
    {
    }
}
