using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace E_Commerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : ApiBaseController
    {
        private readonly IAuthenticationService _authenticationService;

        public AuthenticationController(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }
        // Login
        [HttpPost("Login")]
        public async Task<ActionResult<UserDto>> Login(LoginDto loginDto , CancellationToken ct = default)
        => ToActionResult(await _authenticationService.LoginAsync(loginDto, ct));

        //Register
        [HttpPost("Register")]
        public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto, CancellationToken ct = default)
            => ToActionResult(await _authenticationService.RegisterAsync(registerDto, ct));

        // check email exists
        [HttpGet("emailexists")]
        public async Task<ActionResult<bool>> CheckEmail([FromQuery]string email , CancellationToken ct = default)
        {
           return ToActionResult(await _authenticationService.CheckEmailExistsAsync(email));
        }
        // get current user
        [Authorize]
        [HttpGet("currentuser")]
        public async Task<ActionResult<UserDto>> GetCurrentUser(CancellationToken ct = default)
        {
            var email = User.FindFirstValue(ClaimTypes.Email) ?? throw new UnauthorizedAccessException("No Email Claim Found");
            return ToActionResult(await _authenticationService.GetCurrentUserAsync(email, ct));
        }
        // get current user address
        [Authorize]
        [HttpGet("address")]
        public async Task<ActionResult<AddressDto>> GetCurrentUserAddress(CancellationToken ct = default)
            =>ToActionResult(await _authenticationService.GetUserAddressAsync(GetUserEmailFromTokken(), ct));

        // update current user address
        [Authorize]
        [HttpPut("address")]
        public async Task<ActionResult<AddressDto>> UpdateOrInsertUserAddress(AddressDto address, CancellationToken ct = default)
            => ToActionResult(await _authenticationService.UpSertUserAddressAsync(GetUserEmailFromTokken(), address, ct));
        
    }
}
