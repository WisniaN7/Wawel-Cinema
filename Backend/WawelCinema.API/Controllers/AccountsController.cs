using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WawelCinema.DTOs.Accounts;
using WawelCinema.Helpers;
using WawelCinema.Interfaces;
using WawelCinema.Models;

namespace WawelCinema.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountsController : ControllerBase {
    private readonly UserManager<CinemaUser> _userManager;
    private readonly ITokenService _tokenService;

    public AccountsController(UserManager<CinemaUser> userManager, ITokenService tokenService) {
        _userManager = userManager;
        _tokenService = tokenService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDTO user) {
        try {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var cinemaUser = new CinemaUser {
                UserName = user.UserName,
                Email = user.Email,
            };

            IdentityResult createdUser = await _userManager.CreateAsync(cinemaUser, user.Password);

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