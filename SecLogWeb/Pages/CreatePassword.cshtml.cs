using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using System.Text;
using SecLogWeb.Data;
using SecLogWeb.Models;

namespace SecLogWeb.Pages
{
    public class CreatePasswordModel : PageModel
    {
        private readonly AppDbContext _db;

        public CreatePasswordModel(AppDbContext db)
        {
            _db = db;
        }

        [BindProperty(SupportsGet = true)]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        public string Password { get; set; } = string.Empty;

        [BindProperty]
        public string ConfirmPassword { get; set; } = string.Empty;

        public void OnGet()
        {
            // Email can be shown or used to prefill if passed from register
        }

        public IActionResult OnPost()
        {
            // Basic validation
            if (string.IsNullOrWhiteSpace(Password) || string.IsNullOrWhiteSpace(ConfirmPassword))
            {
                ModelState.AddModelError(string.Empty, "Vul beide wachtwoordvelden in.");
                return Page();
            }

            if (Password.Length < 6)
            {
                ModelState.AddModelError(string.Empty, "Wachtwoord moet minimaal 6 tekens bevatten.");
                return Page();
            }

            // Require at least one non-alphanumeric (special) character
            if (!Regex.IsMatch(Password, "[^a-zA-Z0-9]"))
            {
                ModelState.AddModelError(string.Empty, "Wachtwoord moet minstens één speciaal teken bevatten (bijv. !@#%).");
                return Page();
            }

            if (Password != ConfirmPassword)
            {
                ModelState.AddModelError(string.Empty, "Wachtwoorden komen niet overeen met elkaar.");
                return Page();
            }

            // Save the new user to the database (if not exists)
            var email = Email?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(email))
            {
                ModelState.AddModelError(string.Empty, "E-mailadres ontbreekt.");
                return Page();
            }

            // Check if user already exists
            var existing = _db.Users.FirstOrDefault(u => u.Email.ToLower() == email.ToLower());
            if (existing != null)
            {
                ModelState.AddModelError(string.Empty, "Er bestaat al een account met dit e-mailadres.");
                return Page();
            }

            // Create salt + hash using PBKDF2
            using var rng = RandomNumberGenerator.Create();
            var saltBytes = new byte[16];
            rng.GetBytes(saltBytes);
            var hashBytes = Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(Password), saltBytes, 100_000, HashAlgorithmName.SHA256, 32);

            var user = new User
            {
                Email = email,
                PasswordSalt = Convert.ToBase64String(saltBytes),
                PasswordHash = Convert.ToBase64String(hashBytes),
                CreatedAt = DateTime.UtcNow
            };

            _db.Users.Add(user);
            _db.SaveChanges();

            // After creating the account, redirect to login
            return RedirectToPage("/Login");
        }
    }
}
