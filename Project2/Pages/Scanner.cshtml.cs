using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Project2.Pages;

public class ScannerModel : PageModel
{
    [BindProperty]
    public string QrCode { get; set; } = string.Empty;

    public ScanResult? Result { get; set; }

    public class ScanResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
        public int Points { get; set; }
        public bool QuestUpdated { get; set; }
    }

    public void OnGet() { }

    public IActionResult OnPost()
    {
        if (string.IsNullOrEmpty(QrCode)) return Page();

        // Simulate logic from your React reference
        if (QrCode.StartsWith("SHOP-"))
        {
            Result = new ScanResult
            {
                Success = true,
                Message = $"Successfully checked in at {QrCode}!",
                Points = 10,
                QuestUpdated = true
            };
        }
        else
        {
            Result = new ScanResult
            {
                Success = false,
                Message = "Invalid QR code. Please try again."
            };
        }

        return Page();
    }
}