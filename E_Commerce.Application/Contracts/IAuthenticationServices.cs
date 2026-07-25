using E_Commerce.Application.Common;
using E_Commerce.Application.DTO_s;
using E_Commerce.Application.DTO_s.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Contracts
{
    public interface IAuthenticationServices
    {
        Task<Result<UserDto>> LoginAsync(LoginDto loginDto, CancellationToken ct = default);
        Task<Result<UserDto>>RegisterAsync(RegisterDto registerDto, CancellationToken ct = default);
        Task<Result<bool>>CheckEmailAsync(string email, CancellationToken ct = default);
        Task<Result<AddressDto>>GetUserAddressAsyc(string email, CancellationToken ct = default);
        Task<Result<AddressDto>>UpdateUserAddressAsync(AddressDto addressDto,string email,CancellationToken ct = default);

        Task<Result<UserDto>> GetCurrentUser(string email, CancellationToken ct = default);

    }
}
