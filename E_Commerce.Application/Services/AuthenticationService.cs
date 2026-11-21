using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Services
{
    internal class AuthenticationService : IAuthenticationService
    {
        private readonly IIdentityService _identityService;
        private readonly ITokenService _tokenService;

        public AuthenticationService(IIdentityService identityService , ITokenService tokenService)
        {
            _identityService = identityService;
            _tokenService = tokenService;
        }

        public async Task<Result<bool>> CheckEmailExistsAsync(string email, CancellationToken ct = default)
            => await _identityService.EmailExistsAsync(email, ct);

        public async Task<Result<UserDto>> GetCurrentUserAsync(string email, CancellationToken ct = default)
        {
            var userResult =  await _identityService.FindUserByEmailAsync(email);
            var rolesResult = await _identityService.GetUserRoles(email);
            var roles = rolesResult.Data;
            var user = userResult.Data;
            var tokent =  _tokenService.GenerateToken(user.Id, user.Email, user.UserName, roles);

            return new UserDto() { DisplayName = user.DisplayName , Email = email , Token = tokent };
        }

        public Task<Result<AddressDto>> GetUserAddressAsync(string email, CancellationToken ct = default)
        {
            return _identityService.GetUserAddressByEmailAsync(email, ct);
        }

        public async Task<Result<UserDto>> LoginAsync(LoginDto loginDto, CancellationToken ct = default)
        {
            // Get User By Email
            var userResult = await _identityService.FindUserByEmailAsync(loginDto.Email, ct);
            if (!userResult.IsSuccess)
                return Result<UserDto>.Fail(userResult.Errors);

            // Check Password
            var passwordResult = await _identityService.CheckPasswordAsync(loginDto.Email, loginDto.Password);
            if(!passwordResult.IsSuccess)
                return Result<UserDto>.Fail(userResult.Errors);
            if (!passwordResult.Data)
                return Result<UserDto>.Fail(Error.Unauthorized("Invalid Email Or Password"));
            


            var rolesResult = await _identityService.GetUserRoles(loginDto.Email);
            if (!rolesResult.IsSuccess)
                return Result<UserDto>.Fail(rolesResult.Errors);
            var roles = rolesResult.Data;
            var user = userResult.Data;
            var token = _tokenService.GenerateToken(user.Id, user.Email, user.UserName, roles);

            return new UserDto()
            {
                Email = user.Email,
                DisplayName = user.DisplayName,
                Token = token
            };
            
            // Return Result + UserDto
        }

        public async Task<Result<UserDto>> RegisterAsync(RegisterDto registerDto, CancellationToken ct = default)
        {
            var userResult = await _identityService.CreateuserAsync(registerDto, ct);
            if (!userResult.IsSuccess)
                return Result<UserDto>.Fail(userResult.Errors);
            var rolesResult = await _identityService.GetUserRoles(registerDto.Email);
            if (!rolesResult.IsSuccess)
                return Result<UserDto>.Fail(rolesResult.Errors);


            var roles = rolesResult.Data;
            var user = userResult.Data;
            var token = _tokenService.GenerateToken(user.Id, user.Email, user.UserName, roles);

            return Result<UserDto>.Ok(new UserDto()
                {
                    Email = user.Email,
                    DisplayName = user.DisplayName,
                    Token = token
                });
            
        }

        public async Task<Result<AddressDto>> UpSertUserAddressAsync(string email, AddressDto addressDto, CancellationToken ct = default)
        {
            return await _identityService.UpdateOrInsertUserAddressAsync(email, addressDto, ct);
        }
    }
}
