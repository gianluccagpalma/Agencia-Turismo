using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Web.Pages;

public class LoginModel : PageModel
{
    [BindProperty, Required(ErrorMessage = "Informe o usuário.")]
    public string Usuario { get; set; } = "";

    [BindProperty, Required(ErrorMessage = "Informe a senha.")]
    public string Senha { get; set; } = "";

    public async Task<IActionResult> OnPostAsync(string? returnUrl)
    {
        if (!ModelState.IsValid)
            return Page();

        var usuarioConfigurado = HttpContext.RequestServices
            .GetRequiredService<IConfiguration>()
            .GetValue<string>("DemoCredentials:Username");
        var senhaConfigurada = HttpContext.RequestServices
            .GetRequiredService<IConfiguration>()
            .GetValue<string>("DemoCredentials:Password");

        if (string.IsNullOrWhiteSpace(usuarioConfigurado) || string.IsNullOrWhiteSpace(senhaConfigurada)
            || Usuario != usuarioConfigurado || Senha != senhaConfigurada)
        {
            ModelState.AddModelError(string.Empty, "Usuário ou senha inválidos.");
            return Page();
        }

        var identidade = new ClaimsIdentity(CookieAuthenticationDefaults.AuthenticationScheme);
        identidade.AddClaim(new Claim(ClaimTypes.Name, Usuario));
        await HttpContext.SignInAsync(new ClaimsPrincipal(identidade));

        if (Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);

        return RedirectToPage("/Index");
    }

    public async Task<IActionResult> OnPostSairAsync()
    {
        await HttpContext.SignOutAsync();
        return RedirectToPage("/Index");
    }
}
