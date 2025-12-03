using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;


namespace SecLogWeb.Pages
{
    public class LoginModel : PageModel
    {

        public LoginModel()
        {
        }

        [BindProperty]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        public string Password { get; set; } = string.Empty;

        public void OnGet()
        {

        }

        public IActionResult OnPost()
        {
            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
            {
                ModelState.AddModelError(string.Empty, "Vul e-mail en wachtwoord in.");
                return Page();
            }

            Db db = new Db();
            var users = db.GetAllUsers();

            //var saltBytes = Convert.FromBase64String(user.PasswordSalt);
            //var expectedHash = Convert.FromBase64String(user.PasswordHash);
            //var computed = Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(Password), saltBytes, 100_000, HashAlgorithmName.SHA256, expectedHash.Length);
            //if (CryptographicOperations.FixedTimeEquals(computed, expectedHash))
            //{
            //    return RedirectToPage("/Dashboard");
            //}

            // Try database first
            var email = Email.Trim();
            var user = users.FirstOrDefault(u => u.Email.ToLower() == email.ToLower());
            if (user != null)
            {
                try
                {
                    // TODO - Hash and check
                    if(user.PasswordHash == Password)
                    {
                        return RedirectToPage("/Dashboard");
                    }

                    ModelState.AddModelError(string.Empty, "Verkeerd e-mail of wachtwoord.");
                    return Page();
                }
                catch
                {
                    ModelState.AddModelError(string.Empty, "Verkeerd e-mail of wachtwoord.");
                    return Page();
                }
            }

            //// Fallback to the legacy hardcoded admin account for convenience
            //if (Email == "admin@admin.com" && Password == "1234")
            //{
            //    return RedirectToPage("/Dashboard");
            //}

            ModelState.AddModelError(string.Empty, "Onjuiste inloggegevens.");
            return Page();
        }
    }
}
