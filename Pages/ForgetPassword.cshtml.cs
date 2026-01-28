using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace OnlineShop.Pages
{
    public class ForgotPasswordModel : PageModel
    {
        private readonly UserManager<IdentityUser> _userManager;

        public ForgotPasswordModel(UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; }
        }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = await _userManager.FindByEmailAsync(Input.Email);
            if (user == null)
            {
                // برای امنیت، حتی اگر ایمیل وجود نداشته باشد، پیام مشابه نشان می‌دهیم
                ModelState.AddModelError(string.Empty, "اگر ایمیل شما در سیستم ثبت شده باشد، لینک بازنشانی ارسال می‌شود.");
                return Page();
            }

            // تولید توکن برای بازنشانی رمز عبور
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            // لینک بازنشانی رمز عبور (می‌توان SMTP یا ایمیل واقعی اضافه کرد)
            var resetLink = Url.Page(
                "/ResetPassword",
                pageHandler: null,
                values: new { token, email = Input.Email },
                protocol: Request.Scheme);

            // TODO: ارسال ایمیل به کاربر با resetLink

            ModelState.AddModelError(string.Empty, "لینک بازنشانی رمز عبور به ایمیل شما ارسال شد (در نسخه آزمایشی چاپ نشده است).");

            return Page();
        }
    }
}

