using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.RegularExpressions;

public class IndexModel : PageModel
{
    [BindProperty]
    public string Username { get; set; }

    [BindProperty]
    public string Password { get; set; }

    [BindProperty]
    public string Role { get; set; }

    public string Message { get; set; }

    public IActionResult OnPost()
    {
        // USER ID VALIDATION
        if (string.IsNullOrWhiteSpace(Username) ||
            Username.Length < 5 || Username.Length > 20)
        {
            Message = "User ID must be between 5 and 20 characters.";
            return Page();
        }

        // PASSWORD VALIDATION
        string passwordPattern =
            @"^(?=.*[a-z])(?=.*[A-Z])(?=.*[^a-zA-Z0-9]).{1,30}$";

        if (!Regex.IsMatch(Password, passwordPattern))
        {
            Message =
                "Password must contain at least one uppercase, one lowercase and one special character.";
            return Page();
        }

        // LOGIN SUCCESS (NO HARD-CODED VALUES)
        // Redirect based on selected role
        if (Role == "Customer")
        {
            return RedirectToPage("Customer");
        }
        else if (Role == "Admin")
        {
            return RedirectToPage("Admin");
        }

        Message = "Invalid role selected.";
        return Page();
    }
}
