using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using AcademyCore.API.Models.DTO;
using AcademyCore.API.Repositories;

namespace AcademyCore.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ITokenRepository _tokenRepository;

        public AuthController(UserManager<IdentityUser> userManager, ITokenRepository tokenRepository)
        {
            _userManager = userManager;
            _tokenRepository = tokenRepository;
        }

        [HttpPost]
        [Route("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var identityUser = new IdentityUser
            {
                UserName = registerDto.Email,
                Email = registerDto.Email
            };

            var identityResult = await _userManager.CreateAsync(identityUser, registerDto.Password);

            if (identityResult.Succeeded)
            {
                return Ok("Registration successful.");
            }

            return BadRequest(identityResult.Errors);
        }

        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = await _userManager.FindByEmailAsync(loginDto.Email);

            if (user != null)
            {
                var checkPasswordResult = await _userManager.CheckPasswordAsync(user, loginDto.Password);

                if (checkPasswordResult)
                {
                    var token = _tokenRepository.CreateJwtToken(user.Email!, "User");

                    var response = new LoginResponseDto
                    {
                        Email = user.Email!,
                        Token = token
                    };

                    return Ok(response);
                }
            }

            return BadRequest("Invalid username or password.");
        }
    }
}