using Ecomerece.Application.Contructs;
using Ecomerece.Application.Dto_s;
using Ecomerece.Application.Dto_s.Identity;
using Ecomerece.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecomerece.Api.Controllers
{
   
    public class AuthController : BaseApiController
    {
        private readonly IAuthServices AuthServices;

        public AuthController(IAuthServices  AuthServices)
        {
            this.AuthServices = AuthServices;
        }

        [HttpPost("login")]
        public async Task<ActionResult<UserDto>> Login(LoginDto loginDto, CancellationToken ct = default)
        {
            return ToActionResult(await AuthServices.LoginAsync(loginDto, ct));
        }
        [HttpPost("Register")]
        public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto, CancellationToken ct = default)
        {
            return ToActionResult(await AuthServices.RegisterAsync(registerDto, ct));
        }
        [HttpGet("emailExists")]
        public async Task<ActionResult<bool>> CheckEmail([FromQuery]string email, CancellationToken ct = default)
        {
            return ToActionResult(await AuthServices.CheckEmailExistsAsync(email, ct));
        }
        [HttpGet("CurrentUser")]
        [Authorize]
        public async Task<ActionResult<UserDto>> getCurrentUser([FromQuery] string email, CancellationToken ct = default)
        {
            return ToActionResult(await AuthServices.GetCurrentUser(email, ct));
        }
        [Authorize]
        [HttpGet("address")]
        public async Task<ActionResult<AddressDto>> getUserAddresses([FromQuery] string email, CancellationToken ct = default)
        {
            return ToActionResult(await AuthServices.GetUserAddressAsync(email, ct));
        }
        [Authorize]
        [HttpPost("address")]
        public async Task<ActionResult<AddressDto>> UpdateUser([FromQuery] string email, [FromBody]  AddressDto addressDto,CancellationToken ct = default)
        {
            return ToActionResult(await AuthServices.UpdateUserAddressAsync(email, addressDto, ct));
        }
    }
}
