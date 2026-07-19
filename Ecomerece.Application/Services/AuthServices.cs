using Ecomerece.Application.Common;
using Ecomerece.Application.Contructs;
using Ecomerece.Application.Dto_s;
using Ecomerece.Application.Dto_s.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Application.Services
{
    public class AuthServices : IAuthServices
    {
        private readonly IIdentityServices identityServices;
        private readonly ITokenServices tokenServices;

        public AuthServices(IIdentityServices identityServices , ITokenServices tokenServices)
        {
            this.identityServices = identityServices;
            this.tokenServices = tokenServices;
        }

       

        public async Task<Result<UserDto>> LoginAsync(LoginDto loginDto, CancellationToken ct = default)
        {
            var userResult = await identityServices.FindByEmailAsync(loginDto.Email, ct);
            if (!userResult.IsSucced)
            {
                return Result<UserDto>.Fail(Error.Unauthorized("Fail", "Wrong Credentials"));
            }
            var checkPassword = await identityServices.CheckPasswordAsync(loginDto.Email, loginDto.Password);
            if (!checkPassword.IsSucced)
            {
                return Result<UserDto>.Fail(Error.Unauthorized("Fail", "Wrong Credentials"));
            }
            var roleRes = await identityServices.GetRolesAsync(userResult.value.Email);
            var Token = tokenServices.CreateToken(userResult.value.Id , userResult.value.Email , userResult.value.DisplayName , roleRes.value);
            return Result<UserDto>.Ok(new UserDto()
            {
                Email = userResult.value.Email,
                DisplayName = userResult.value.DisplayName,
                Token = Token
            });

        }

        public async Task<Result<UserDto>> RegisterAsync(RegisterDto registerDto, CancellationToken ct = default)
        {

            var userResult = await identityServices.CreateUser(registerDto , ct);
            if (!userResult.IsSucced)
            {
                return Result<UserDto>.Fail(userResult.Errors);

            }
            var roleRes = await identityServices.GetRolesAsync(userResult.value.Email);
            var Token = tokenServices.CreateToken(userResult.value.Id, userResult.value.Email, userResult.value.DisplayName, roleRes.value);

            return Result<UserDto>.Ok(new UserDto()
            {
                Email = userResult.value.Email,
                DisplayName = userResult.value.DisplayName,
                Token = Token
            });
        }

        public async Task<Result<AddressDto>> UpdateUserAddressAsync(string email, AddressDto addressDto, CancellationToken ct = default)
        {
            return await identityServices.UpdateAddressAsync(email , addressDto, ct);
        }

        public async Task<Result<bool>> CheckEmailExistsAsync(string email, CancellationToken ct = default)
        {
            var res =  await identityServices.EmailExistsAsync(email, ct);
            return res;
        }

        public async Task<Result<AddressDto>> GetUserAddressAsync(string email, CancellationToken ct = default)
        {
            var res = await identityServices.GetAddressByEmailAsync(email, ct);
            if(!res.IsSucced) return Result<AddressDto>.Fail(res.Errors);
            return Result<AddressDto>.Ok(res.value);
        }

        public async Task<Result<UserDto>> GetCurrentUser(string email, CancellationToken ct = default)
        {
            var userResult = await identityServices.FindByEmailAsync(email, ct);
            if (!userResult.IsSucced)
            {
                return Result<UserDto>.Fail(userResult.Errors);

            }
            var roleRes = await identityServices.GetRolesAsync(userResult.value.Email);
            var Token = tokenServices.CreateToken(userResult.value.Id, userResult.value.Email, userResult.value.DisplayName, roleRes.value);

            return Result<UserDto>.Ok(new UserDto()
            {
                Email = userResult.value.Email, 
                DisplayName = userResult.value.DisplayName,
                Token = Token
            });
        }
    }
}
