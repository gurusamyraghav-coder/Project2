using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Project2.Pages;

public class OnboardingModel : PageModel
{
    // Tracks which step the user is currently seeing
    [BindProperty(SupportsGet = true)]
    public string CurrentStep { get; set; } = "welcome";

    public bool HasActiveQuest { get; set; } = true; // Set to true for demo purposes

    public void OnGet(string step)
    {
        if (!string.IsNullOrEmpty(step))
        {
            CurrentStep = step;
        }
    }

    public IActionResult OnPostSelectTrail(string trailType)
    {
        // Logic: Save trailType to database/session here if needed

        // Redirect back to the Home page (Index)
        return RedirectToPage("/Index", new { reset = true });
    }
}