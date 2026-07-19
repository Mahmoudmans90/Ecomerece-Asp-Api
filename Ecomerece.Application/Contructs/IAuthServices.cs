using Ecomerece.Application.Common;
using Ecomerece.Application.Dto_s;
using Ecomerece.Application.Dto_s.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Application.Contructs
{
    public interface IAuthServices
    {
        Task<Result<UserDto>> LoginAsync(LoginDto loginDto, CancellationToken ct = default);
        Task<Result<UserDto>> RegisterAsync(RegisterDto registerDto, CancellationToken ct = default);
        Task<Result<bool>> CheckEmailExistsAsync(string email, CancellationToken ct = default);
        Task<Result<AddressDto>> GetUserAddressAsync(string email, CancellationToken ct = default);
        Task<Result<AddressDto>> UpdateUserAddressAsync(string email , AddressDto addressDto, CancellationToken ct = default);
        Task<Result<UserDto>> GetCurrentUser(string email, CancellationToken ct = default);
    }
}
