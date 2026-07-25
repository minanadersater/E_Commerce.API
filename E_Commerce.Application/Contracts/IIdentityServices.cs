using E_Commerce.Application.Common;
using E_Commerce.Application.DTO_s.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Contracts
{
    public interface IIdentityServices
    {
        Task<Result<IdentityUserResult>>FindByEmailAsync(string email,CancellationToken ct=default);
        Task<Result<bool>>CheckPasswordAsync(string email,string password,CancellationToken ct=default);
        Task<Result<IdentityUserResult>>CreateUser(RegisterDto registerDto,CancellationToken ct=default);
        Task<Result<IEnumerable<String>>>GetRolesAsync(string email);
        Task<Result<AddressDto>> GetAddressByEmailAsync(String email,CancellationToken ct);
        Task<Result<AddressDto>> UpdateAddressAsync(String email,AddressDto addressDto,CancellationToken ct);
        Task<Result<bool>>EmailExistsAsync(String email,CancellationToken ct);
    }

}
