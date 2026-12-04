using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WawelCinema.DTOs.Accounts;
using WawelCinema.Helpers;
using WawelCinema.Interfaces;
using WawelCinema.Models;
using SignInResult = Microsoft.AspNetCore.Identity.SignInResult;

namespace WawelCinema.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountsController : ControllerBase {
    private readonly UserManager<CinemaUser> _userManager;
    private readonly SignInManager<CinemaUser> _signInManager;
    private readonly ITokenService _tokenService;

    public AccountsController(UserManager<CinemaUser> userManager, SignInManager<CinemaUser> signInManager, ITokenService tokenService) {
        _userManager = userManager;
        _signInManager = signInManager;
        _tokenService = tokenService;
    }

    [HttpPost("login")]
    [ProducesResponseType<IEnumerable<NewUserDTO>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginDTO loginDTO) {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        
        CinemaUser? user = await _userManager.FindByNameAsync(loginDTO.UserName);
        
        if (user == null)
            return Unauthorized("Invalid username or password");

        SignInResult result = await _signInManager.CheckPasswordSignInAsync(user, loginDTO.Password, false);
        
        if (!result.Succeeded)
            return Unauthorized("Invalid username or password");

        var loginResult = new NewUserDTO {
            UserName = user.UserName,
            Email = user.Email,
            Token = _tokenService.CreateToken(user)
        };

        return Ok(loginResult);
    }

    [HttpPost("register")]
    [ProducesResponseType<NewUserDTO>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Register([FromBody] RegisterDTO registerDTO) {
        try {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var cinemaUser = new CinemaUser {
                UserName = registerDTO.UserName,
                Email = registerDTO.Email,
            };

            IdentityResult createdUser = await _userManager.CreateAsync(cinemaUser, registerDTO.Password);

            if (!createdUser.Succeeded)
                return StatusCode(500, createdUser.Errors);

            IdentityResult roleResult = await _userManager.AddToRoleAsync(cinemaUser, UserRoleHelpers.USER);
            
            var createdUserDTO = new NewUserDTO {
                UserName = cinemaUser.UserName,
                Email = cinemaUser.Email,
                Token = _tokenService.CreateToken(cinemaUser)
            };

            return roleResult.Succeeded
                ? Ok(createdUserDTO)
                : StatusCode(500, roleResult.Errors);
        } catch (Exception e) {
            return StatusCode(500, e.Message);
        }
    }
}