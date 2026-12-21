using KASHOP.BLL.common;
using KASHOP.DAL.DTO.Requests;
using KASHOP.DAL.DTO.Responses;
using KASHOP.DAL.Models;
using KASHOP.DAL.Repositories;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;

namespace KASHOP.BLL
{
    public class AuthService : IAuthService
    { 
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _config;
        private readonly ITokenService _tokenService;
        private readonly SignInManager<ApplicationUser> _signinManager;
        private readonly IEmailService _emailSender;
        private readonly ILogger<AuthService> _logger;
        private readonly IUnitofWork _unitofWork;
        public AuthService(UserManager<ApplicationUser> userManager, IConfiguration config, ITokenService tokenService, SignInManager<ApplicationUser> signinManager,IEmailService emailSender, ILogger<AuthService> logger, IUnitofWork unitofWork)
        {
            _userManager = userManager;
            _config = config;
            _tokenService = tokenService;
            _signinManager = signinManager;
            _emailSender = emailSender;
            _logger = logger;
            _unitofWork = unitofWork;
        }
        public async Task<Result<bool>> RegisterAsync(RegisterRequest registerRequest)
        {
            var user=registerRequest.Adapt<ApplicationUser>();
            var result = await _userManager.CreateAsync(user, registerRequest.Password);

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var encodedToken = Uri.EscapeDataString(token);
            var confirmationLink = $"https://localhost:7139/api/auth/confirm-email?userId={user.Id}&token={encodedToken}";

           
            await _emailSender.SendEmailAsync(user.Email, "Confirm your email",
                "<div>" +
                $"<h1>Welcome to KASHOP!</h1>" +
                $"<p>Please confirm your email by clicking " +
                $"<a href='{confirmationLink}'>here</a>.</p>" +
                "</div>");
            Console.WriteLine($"Confirmation link: {confirmationLink}");
            if (!result.Succeeded)
            {
                return Result<bool>.Validation(result.Errors.Select(e => e.Description).ToList());
            }
            await _userManager.AddToRoleAsync(user, "User");
            _logger.LogInformation("User {Email} registered successfully.", user.Email);
            return Result<bool>.Success(true);
        }
       public async Task<Result<AuthTokens>> LoginAsync(LoginRequest loginRequest)
        {
            var user = await _userManager.FindByEmailAsync(loginRequest.Email);

            if (user == null)
            {
                return Result<AuthTokens>.UnAuthorized(new List<string> { "Invalid email or password." });
            }
            var result = await _signinManager.CheckPasswordSignInAsync(user, loginRequest.Password, true);
            if(result.IsNotAllowed)
            {
                return Result<AuthTokens>.Forbidden(new List<string> { "Email confirmation is required." });
            }
            if (result.IsLockedOut)
            {
                return Result<AuthTokens>.Forbidden(new List<string> { "User account is locked out." });
            }
            if(!result.Succeeded)
            {
                return Result<AuthTokens>.UnAuthorized(new List<string> { "Invalid email or password." });
            }   
            var token = await _tokenService.GenerateTokenAsync(user);
            var refreshToken = await _tokenService.GenerateRefreshToken();
            var expiresAt = DateTime.UtcNow.AddDays(int.Parse(_config["Jwt:RefreshTokenExpirationDays"])); // Set the expiration time for the refresh token

           await _unitofWork.RefreshTokens.CreateAsync(new RefreshToken
           {
               TokenHash = _tokenService.HashRefreshToken(refreshToken),
               UserId = user.Id,
               CreatedAt = DateTime.UtcNow,
               ExpiresAt = expiresAt
           });
            await _unitofWork.SaveChangesAsync();
            var authTokens = new AuthTokens
            {
                AccessToken = token,
                RefreshToken = refreshToken,
                RefreshTokenExpiresAt = expiresAt
            };
            return Result<AuthTokens>.Success(authTokens);
        }

        public async Task<Result<bool>> ConfirmEmailAsync(string userId, string token)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return Result<bool>.Validation(new List<string> { "User not found." });
            }
            if(user.EmailConfirmed)
            {
                return Result<bool>.Validation(new List<string> { "Email is already confirmed." });
            }
            var result = await _userManager.ConfirmEmailAsync(user, token);
         
            return result.Succeeded ? Result<bool>.Success(true) : Result<bool>.Validation(new List<string> { "Email confirmation failed." });
        }

        public async Task<Result<string>> RefreshTokenAsync(string refreshToken)
        {
            var hashedToken = _tokenService.HashRefreshToken(refreshToken);
            var storedToken = await _unitofWork.RefreshTokens.GetOneAsync(
                filter :t => t.TokenHash == hashedToken ,
                includes:[t=>t.User]
                );
            
            if (storedToken == null || !storedToken.IsActive)
            {
                _logger.LogWarning("Invalid or expired refresh token attempted.");
                return Result<string>.UnAuthorized(new List<string> { "Invalid or expired refresh token." });
            }
            var accessToken = await _tokenService.GenerateTokenAsync(storedToken.User);
            return Result<string>.Success(accessToken);
        }
        public async Task<Result<bool>> LogoutAsync(string refreshToken)
        {
            var hashedToken = _tokenService.HashRefreshToken(refreshToken);
            var storedToken = await _unitofWork.RefreshTokens.GetOneAsync(
                filter: t => t.TokenHash == hashedToken,
                tracked: true
            );
            if (storedToken == null || !storedToken.IsActive)
            {
                return Result<bool>.Success(true); // Token is already invalid or expired, consider it logged out
            }
            storedToken.RevokedAt = DateTime.UtcNow;
            await _unitofWork.SaveChangesAsync();
            return Result<bool>.Success(true);
        }
    }
}
