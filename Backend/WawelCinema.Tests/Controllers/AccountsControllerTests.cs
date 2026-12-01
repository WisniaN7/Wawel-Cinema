using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Moq;
using WawelCinema.Controllers;
using WawelCinema.DTOs.Accounts;
using WawelCinema.Helpers;
using WawelCinema.Interfaces;
using WawelCinema.Models;

namespace WawelCinema.Tests.Controllers;

[TestFixture]
public class AccountsControllerTests {
    private Mock<UserManager<CinemaUser>> _mockUserManager;
    private Mock<SignInManager<CinemaUser>> _mockSignInManager;
    private Mock<ITokenService> _mockTokenService;
    private AccountsController _controller;

    [SetUp]
    public void Setup() {
        _mockUserManager = new Mock<UserManager<CinemaUser>>(Mock.Of<IUserStore<CinemaUser>>(), null, null, null, null, null, null, null, null);
        
        _mockSignInManager = new Mock<SignInManager<CinemaUser>>(
            _mockUserManager.Object,
            Mock.Of<IHttpContextAccessor>(),
            Mock.Of<IUserClaimsPrincipalFactory<CinemaUser>>(),
            null, null, null, null
        );

        _mockTokenService = new Mock<ITokenService>();
        _controller = new AccountsController(_mockUserManager.Object, _mockSignInManager.Object, _mockTokenService.Object);
    }

    [Test]
    public async Task Login_ValidCredentials_ReturnsOkResultWithNewUserDTO() {
        var loginDTO = new LoginDTO {
            UserName = "testuser",
            Password = "TestPassword123"
        };

        var expectedUser = new CinemaUser {
            UserName = loginDTO.UserName,
            Email = "testuser@email.com",
        };

        const string TEST_TOKEN = "test-token";

        _mockUserManager.Setup(um => um.FindByNameAsync(It.IsAny<string>()))
            .ReturnsAsync(expectedUser);

        _mockSignInManager.Setup(sm => sm.CheckPasswordSignInAsync(It.IsAny<CinemaUser>(), It.IsAny<string>(), It.IsAny<bool>()))
            .ReturnsAsync(Microsoft.AspNetCore.Identity.SignInResult.Success);

        _mockTokenService.Setup(ts => ts.CreateToken(It.IsAny<CinemaUser>()))
            .Returns(TEST_TOKEN);

        IActionResult result = await _controller.Login(loginDTO);

        Assert.That(result, Is.InstanceOf<OkObjectResult>());
        var okResult = (OkObjectResult)result;
        Assert.That(okResult.Value, Is.InstanceOf<NewUserDTO>());
        var newUserDTO = (NewUserDTO)okResult.Value;

        using (Assert.EnterMultipleScope()) {
            Assert.That(newUserDTO.UserName, Is.EqualTo(expectedUser.UserName));
            Assert.That(newUserDTO.Email, Is.EqualTo(expectedUser.Email));
            Assert.That(newUserDTO.Token, Is.EqualTo(TEST_TOKEN));
        }

        _mockSignInManager.Verify(x => x.CheckPasswordSignInAsync(expectedUser, loginDTO.Password, false), Times.Once);
        _mockTokenService.Verify(x => x.CreateToken(expectedUser), Times.Once);
    }

    [Test]
    public async Task Login_InvalidUsername_ReturnsUnauthorized() {
        var loginDTO = new LoginDTO {
            UserName = "testuser",
            Password = "WrongPassword"
        };
        
        _mockUserManager.Setup(um => um.FindByNameAsync(It.IsAny<string>()))
            .ReturnsAsync(null as CinemaUser);

        IActionResult result = await _controller.Login(loginDTO);
        Assert.That(result, Is.InstanceOf<UnauthorizedObjectResult>());
    }

    [Test]
    public async Task Login_InvalidPassword_ReturnsUnauthorized() {
        var loginDTO = new LoginDTO {
            UserName = "testuser",
            Password = "WrongPassword"
        };
        
        var expectedUser = new CinemaUser {
            UserName = loginDTO.UserName,
            Email = "testuser@email.com",
        };

        _mockUserManager.Setup(um => um.FindByNameAsync(It.IsAny<string>()))
            .ReturnsAsync(expectedUser);
        
        _mockSignInManager.Setup(sm => sm.CheckPasswordSignInAsync(It.IsAny<CinemaUser>(), It.IsAny<string>(), It.IsAny<bool>()))
            .ReturnsAsync(Microsoft.AspNetCore.Identity.SignInResult.Failed);
        
        IActionResult result = await _controller.Login(loginDTO);
        Assert.That(result, Is.InstanceOf<UnauthorizedObjectResult>());
    }

    [Test]
    public async Task Register_ValidUser_ReturnsOkResultWithNewUserDTO() {
        var registerDTO = new RegisterDTO {
            UserName = "testuser",
            Email = "testuser@email.com",
            Password = "TestPassword123"
        };

        const string TEST_TOKEN = "test-token";

        _mockUserManager.Setup(um => um.CreateAsync(It.IsAny<CinemaUser>(), It.IsAny<string>()))
            .ReturnsAsync(IdentityResult.Success);

        _mockUserManager.Setup(um => um.AddToRoleAsync(It.IsAny<CinemaUser>(), It.IsAny<string>()))
            .ReturnsAsync(IdentityResult.Success);

        _mockTokenService.Setup(ts => ts.CreateToken(It.IsAny<CinemaUser>()))
            .Returns(TEST_TOKEN);

        IActionResult result = await _controller.Register(registerDTO);

        Assert.That(result, Is.InstanceOf<OkObjectResult>());
        var okResult = (OkObjectResult)result;
        Assert.That(okResult.Value, Is.InstanceOf<NewUserDTO>());
        var newUserDTO = (NewUserDTO)okResult.Value;

        using (Assert.EnterMultipleScope()) {
            Assert.That(newUserDTO.UserName, Is.EqualTo(registerDTO.UserName));
            Assert.That(newUserDTO.Email, Is.EqualTo(registerDTO.Email));
            Assert.That(newUserDTO.Token, Is.EqualTo(TEST_TOKEN));
        }

        _mockUserManager.Verify(x => x.CreateAsync(It.IsAny<CinemaUser>(), registerDTO.Password), Times.Once);
        _mockUserManager.Verify(x => x.AddToRoleAsync(It.IsAny<CinemaUser>(), UserRoleHelpers.USER), Times.Once);
        _mockTokenService.Verify(x => x.CreateToken(It.IsAny<CinemaUser>()), Times.Once);
    }

    [Test]
    public async Task Register_InvalidUser_ReturnsBadRequest() {
        var registerDTO = new RegisterDTO {
            UserName = "testuser",
            Email = "testuser@email.com",
            Password = "TestPassword123"
        };

        IdentityError[] errors = [
            new() {
                Code = "DuplicateEmail",
                Description = "Email already exists."
            }
        ];

        _mockUserManager.Setup(um => um.CreateAsync(It.IsAny<CinemaUser>(), It.IsAny<string>()))
            .ReturnsAsync(IdentityResult.Failed(errors));

        IActionResult result = await _controller.Register(registerDTO);

        Assert.That(result, Is.InstanceOf<ObjectResult>());
        var objectResult = (ObjectResult)result;

        using (Assert.EnterMultipleScope()) {
            Assert.That(objectResult.StatusCode, Is.EqualTo(500));
            Assert.That(objectResult.Value, Is.EqualTo(errors));
        }

        _mockUserManager.Verify(x => x.AddToRoleAsync(It.IsAny<CinemaUser>(), It.IsAny<string>()), Times.Never);
        _mockTokenService.Verify(x => x.CreateToken(It.IsAny<CinemaUser>()), Times.Never);
    }
}