using Ecomerece.Application.Common;
using Ecomerece.Application.Contructs;
using Ecomerece.Application.Dto_s;
using Ecomerece.Application.Dto_s.Identity;
using Ecomerece.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Error = Ecomerece.Application.Common.Error;

namespace Ecomerece.Application.Services
{
    public class IdentityServices : IIdentityServices
    {
        private readonly UserManager<ApplicationUser> userManager;

        public IdentityServices(UserManager<ApplicationUser> userManager) 
        {
            this.userManager = userManager;
        }
        public async Task<Result<bool>> CheckPasswordAsync(string email, string password, CancellationToken ct = default)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user is null)
            {
                return Result<bool>.Fail(Error.NotFound("User.Notfound","User not found"));
            }
            var isValid = await userManager.CheckPasswordAsync(user, password);
            return Result<bool>.Ok(isValid);
        }

        public async Task<Result<IdentityUserResult>> CreateUser(RegisterDto registerDto, CancellationToken ct = default)
        {
            var user = new ApplicationUser()
            {
                Email = registerDto.Email,
                UserName = registerDto.UserName,
                PhoneNumber = registerDto.PhoneNumber,
                DisplayName = registerDto.DisplayName,
            };
            var res = await userManager.CreateAsync(user , registerDto.Password);
            if (!res.Succeeded)
            {
                var errors = res.Errors.Select(e => new Error(e.Code, e.Description)).ToList();
                return Result<IdentityUserResult>.Fail(errors);
            }
            return Result<IdentityUserResult>.Ok(new IdentityUserResult(user.Id , user.Email ,user.DisplayName , user.UserName ));

        }
        public async Task<Result<IEnumerable<string>>> GetRolesAsync(string email)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user is null)
            {
                return Result<IEnumerable<string>>.Fail(Error.NotFound("Email.NotFound", "User not found"));
            }
            var roles = await userManager.GetRolesAsync(user);
            return Result<IEnumerable<string>>.Ok(roles);
        }
       

        public async Task<Result<IdentityUserResult>> FindByEmailAsync(string email, CancellationToken ct = default)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user is null)
            {
                return Result<IdentityUserResult>.Fail(Error.NotFound("User.Notfound", "User not found"));
            }
            else
            {

                return Result<IdentityUserResult>.Ok(new IdentityUserResult(user.Id, user.Email, user.DisplayName, user.UserName));

            }
        }
        public async Task<Result<bool>> EmailExistsAsync(string email, CancellationToken ct = default)
        {
            var res = await userManager.FindByEmailAsync(email) ;
            return res is not null;
        }
        public async Task<Result<AddressDto>> GetAddressByEmailAsync(string email, CancellationToken ct = default)
        {
            var user = await userManager.Users.Include(u => u.Address).FirstOrDefaultAsync(u => u.Email == email , ct);
            if (user is null) return Result<AddressDto>.Fail(Error.NotFound("User.NotFound", "User Not Found"));
            if (user.Address is null) return Result<AddressDto>.Fail(Error.NotFound("Address.NotFound", "No Addres Found For USer"));
            return Result<AddressDto>.Ok(
                new AddressDto()
                {
                    City= user.Address.City,
                    Country = user.Address.Country,
                    FirstName = user.Address.FirstName,
                    LastName = user.Address.LastName,
                    Street = user.Address.Street,
                }
                );
        }

      

        public async Task<Result<AddressDto>> UpdateAddressAsync(string email, AddressDto addressDto, CancellationToken ct = default)
        {
            var user = await userManager.Users.Include(u => u.Address).FirstOrDefaultAsync(u => u.Email == email, ct);
            if (user is null) return Result<AddressDto>.Fail(Error.NotFound("User.NotFound", "User Not Found"));
            if (user.Address is null){
                user.Address = new Address()
                {
                    City = addressDto.City,
                    Country = addressDto.Country,
                    FirstName = addressDto.FirstName,
                    LastName = addressDto.LastName,
                    Street = addressDto.Street,
                };
            }
            else
            {
                user.Address.City = addressDto.City;
                user.Address.Country = addressDto.Country;
                user.Address.FirstName = addressDto.FirstName;
                user.Address.LastName = addressDto.LastName;
                user.Address.Street = addressDto.Street;
            }
            var res = await userManager.UpdateAsync(user);
            if (!res.Succeeded)
            {
                return Result<AddressDto>.Fail(Error.Failure("Address.Falier", "Falied to update address"));
            }

            return Result<AddressDto>.Ok(addressDto);
        }
    }
}
