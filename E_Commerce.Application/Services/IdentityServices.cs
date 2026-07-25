using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTO_s.Identity;
using E_Commerce.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Services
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
                return Result<bool>.Fail(Error.NotFound("User not found", "User with the provided email does not exist."));
            }

            var isMatch = await userManager.CheckPasswordAsync(user, password);
            return Result<bool>.ok(isMatch);
        }

        public async Task<Result<IdentityUserResult>> CreateUser(RegisterDto registerDto, CancellationToken ct = default)
        {
            var user = new ApplicationUser
            {
                UserName = registerDto.Username,
                Email = registerDto.Email,
                DisplayName = registerDto.DisplayName,
                PhoneNumber = registerDto.PhoneNumber
            };

            var result = await userManager.CreateAsync(user, registerDto.Password);

            if (!result.Succeeded)   // ✅ لو فشل
            {
                var errors = result.Errors.Select(e => new Error(e.Code, e.Description)).ToList();
                return Result<IdentityUserResult>.Fail(errors);
            }

            return Result<IdentityUserResult>.ok(new IdentityUserResult(user.Id, user.UserName, user.Email, user.DisplayName));
        }

        public async Task<Result<bool>> EmailExistsAsync(string email, CancellationToken ct)
        {
            return await userManager.FindByEmailAsync(email) is not null;

        }

        public async Task<Result<IdentityUserResult>> FindByEmailAsync(string email, CancellationToken ct = default)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return Result<IdentityUserResult>.Fail(Error.NotFound("User not found", "User with the provided email does not exist."));
            }
            else
            {
                return Result<IdentityUserResult>.ok(new IdentityUserResult(user.Id, user.UserName, user.Email, user.DisplayName));
            }
        }

        public async Task<Result<AddressDto>> GetAddressByEmailAsync(string email, CancellationToken ct)
        {
            var user =await userManager.Users.Include(u => u.Address).FirstOrDefaultAsync(u => u.Email==email,ct);

            if (user is null) return Result<AddressDto>.Fail(Error.NotFound("user is not found"));

            if(user.Address is null) return Result<AddressDto>.Fail(Error.NotFound("user is not found"));

            return Result<AddressDto>.ok(new AddressDto()
            {
                FirstName = user.Address.FirstName,
                LastName =user.Address.LastName,
                Street = user.Address.Street,
                City=user.Address.City,
                Country=user.Address.Country,



            });
        }

        public async Task<Result<IEnumerable<string>>> GetRolesAsync(string email)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user is null)
            {
                return Result<IEnumerable<string>>.Fail(Error.NotFound("user is not found "));

            }
            var roles = await userManager.GetRolesAsync(user);
            return Result<IEnumerable<string>>.ok(roles);
        }

        public async Task<Result<AddressDto>> UpdateAddressAsync(string email, AddressDto addressDto, CancellationToken ct)
        {
            var user = await userManager.Users.Include( u => u.Address).FirstOrDefaultAsync(u => u.Email == email, ct);
            if (user is null) return Result<AddressDto>.Fail(Error.NotFound("user is not found"));
            if (user.Address is null)
            {
                user.Address = new Address()
                {
                    FirstName = addressDto.FirstName,
                    LastName = addressDto.LastName,
                    Street = addressDto.Street,
                    City = addressDto.City,
                    Country = addressDto.Country,
                };
            }

            else
            {
                user.Address.FirstName = addressDto.FirstName;
                user.Address.LastName = addressDto.LastName;
                user.Address.Street = addressDto.Street;
                user.Address.City = addressDto.City;
                user.Address.Country = addressDto.Country;
            
            }
            var result =await userManager.UpdateAsync(user);
            if (!result.Succeeded)
                return Result<AddressDto>.Fail(Error.Failuer("Can not Update user Address"));
            return Result<AddressDto>.ok(addressDto);

        }
    }
}
