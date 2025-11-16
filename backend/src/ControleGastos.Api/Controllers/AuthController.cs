using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ControleGastos.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly IConfiguration _configuration;

        public AuthController(
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _configuration = configuration;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterModel model)
        {
            if (model == null || string.IsNullOrEmpty(model.Email) || string.IsNullOrEmpty(model.Password))
                return BadRequest(new { Message = "Email and Password are required" });

            var user = new IdentityUser { UserName = model.Email, Email = model.Email };
            var result = await _userManager.CreateAsync(user, model.Password!);

            if (result.Succeeded)
            {
                return Ok(new { Message = "User registered successfully" });
            }

            return BadRequest(new { Errors = result.Errors });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginModel model)
        {
            if (model == null || string.IsNullOrEmpty(model.Email) || string.IsNullOrEmpty(model.Password))
                return BadRequest(new { Message = "Email and Password are required" });

            var result = await _signInManager.PasswordSignInAsync(model.Email!, model.Password!, false, false);

            if (result.Succeeded)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                var token = GenerateJwtToken(user!);
                return Ok(new { Token = token });
            }

            return Unauthorized(new { Message = "Invalid login attempt" });
        }

        [HttpGet("google-login")]
        public IActionResult GoogleLogin()
        {
            var properties = new AuthenticationProperties 
            { 
                RedirectUri = Url.Action("GoogleCallback"),
                Items =
                {
                    { "LoginProvider", "Google" }
                }
            };
            return Challenge(properties, GoogleDefaults.AuthenticationScheme);
        }

                [HttpGet("google-callback")]
                public async Task<IActionResult> GoogleCallback()
                {
                        var result = await HttpContext.AuthenticateAsync(GoogleDefaults.AuthenticationScheme);
                        if (!result.Succeeded)
                                return BadRequest(new { Message = "Google authentication failed" });

                        var email = result.Principal.FindFirstValue(ClaimTypes.Email);
                        if (string.IsNullOrEmpty(email))
                            return BadRequest(new { Message = "Google did not provide an email" });


                        var user = await _userManager.FindByEmailAsync(email);

                        if (user == null)
                        {
                                user = new IdentityUser
                                {
                                        UserName = email,
                                        Email = email,
                                        EmailConfirmed = true
                                };
                                var createResult = await _userManager.CreateAsync(user);
                                if (!createResult.Succeeded)
                                        return BadRequest(new { Message = "Failed to create user" });
                        }
                        if (user == null) return BadRequest(new { Message = "User creation failed" });

                        var token = GenerateJwtToken(user);
                        // Retorna uma página HTML que envia o token de volta para a janela "opener" via postMessage
                        // Isso permite que o frontend abra o endpoint de login do Google em um popup e receba o token
                        var html = $@"<!doctype html>
<html>
    <head>
        <meta charset='utf-8'/>
        <title>Login concluído</title>
    </head>
    <body>
        <script>
            (function() {{
                try {{
                    const token = '{token}';
                    // Envia token para janela que abriu o popup
                    if (window.opener && !window.opener.closed) {{
                        window.opener.postMessage({{ type: 'google_auth', token }}, '*');
                    }}
                }} catch (e) {{}}
                // Fecha o popup
                window.close();
            }})();
        </script>
        <p>Login concluído. Você pode fechar esta janela.</p>
    </body>
</html>";

                        return Content(html, "text/html");
                }

        private string GenerateJwtToken(IdentityUser user)
        {
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id),
                new Claim(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            };

            var keyString = _configuration.GetValue<string>("Jwt:Key");
            if (string.IsNullOrEmpty(keyString)) throw new InvalidOperationException("JWT key not configured");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expireDays = _configuration.GetValue<int?>("Jwt:ExpireDays") ?? 30;
            var expires = DateTime.Now.AddDays(expireDays);

            var token = new JwtSecurityToken(
                _configuration["Jwt:Issuer"],
                _configuration["Jwt:Issuer"],
                claims,
                expires: expires,
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

    public class RegisterModel
    {
        [Required]
        public string? Email { get; set; }

        [Required]
        public string? Password { get; set; }
    }

    public class LoginModel
    {
        [Required]
        public string? Email { get; set; }

        [Required]
        public string? Password { get; set; }
    }
}