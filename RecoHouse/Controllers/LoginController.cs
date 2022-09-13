using Core.Flash;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecoHouse.Dtos;
using RecoHouse.Entities;
using RecoHouse.Repositories.Interfaces;
using RecoHouse.Services.Interfaces;

namespace RecoHouse.Controllers;
public class LoginController : Controller
{
    private readonly IConfiguration _configuration;
    private readonly ITokenService _tokenService;
    private readonly IUserRepository _userRepository;
    private readonly IFlasher _flasher;

    public LoginController(
        IConfiguration configuration,
        ITokenService tokenService,
        IUserRepository userRepository
        , IFlasher flasher
        )
    {
        _configuration = configuration;
        _tokenService = tokenService;
        _userRepository = userRepository;
        _flasher = flasher;
    }

    public IActionResult Index()
    {
        HttpContext.Session.Clear();
        return View();
    }

    [AllowAnonymous]
    [HttpPost]
    public IActionResult Index(User user)
    {
        if (!ModelState.IsValid)
        {
            _flasher.Warning("Please submit all the required forms!", true);
            return View(user);
        }


        IActionResult response = Unauthorized();
        var validUser = GetUser(user);

        if (validUser != null)
        {
            var generatedToken = _tokenService.BuildToken(_configuration["Jwt:Key"].ToString(), _configuration["Jwt:Issuer"].ToString(), validUser);
            if (generatedToken != null)
            {
                HttpContext.Session.SetString("Token", generatedToken);
                return RedirectToAction("Index", "Home");
            }


        }

        _flasher.Warning("Your username and password didn't matched!");
        return RedirectToAction(nameof(Index));
    }

    //[Authorize]
    //[Route("main")]
    //[HttpGet]
    //public IActionResult Main()
    //{
    //    string token = HttpContext.Session.GetString("Token");
    //    if (token == null) { return RedirectToAction(nameof(Index)); }
    //    if (!_tokenService.ValidateToken(_configuration["Jwt:Key"].ToString(), _configuration["Jwt:Issuer"].ToString(), token))
    //    {
    //        return RedirectToAction(nameof(Index));
    //    }
    //    ViewBag.Message = BuildMessage(token, 50);
    //    return RedirectToAction("Index", "Home");
    //}

    public IActionResult Error()
    {
        ViewBag.Message = "An error occured...";
        return View();
    }

    #region Private methods
    private UserDto GetUser(User user)
    {
        // authenticate user code todo
        return _userRepository.GetUser(user);
    }

    private string BuildMessage(string stringToSplit, int chunkSize)
    {
        var data = Enumerable.Range(0, stringToSplit.Length / chunkSize).Select(i => stringToSplit.Substring(i * chunkSize, chunkSize));
        string result = "The generated token is:";
        foreach (string str in data)
        {
            result += Environment.NewLine + str;
        }
        return result;
    }

    public bool IsAdminLogin()
    {
        string token = HttpContext.Session.GetString("Token");
        return true;
    }

    #endregion
}
