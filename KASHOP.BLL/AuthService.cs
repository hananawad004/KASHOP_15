using KASHOP.BLL.common;
using KASHOP.DAL.DTO.Requests;
using KASHOP.DAL.DTO.Responses;
using KASHOP.DAL.Models;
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
        public AuthService(UserManager<ApplicationUser> userManager, IConfiguration config, ITokenService tokenService, SignInManager<ApplicationUser> signinManager,IEmailService emailSender, ILogger<AuthService> logger)
        {
            _userManager = userManager;
            _config = config;
            _tokenService = tokenService;
            _signinManager = signinManager;
            _emailSender = emailSender;
            _logger = logger;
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
       public async Task<Result<LoginResponse>> LoginAsync(LoginRequest loginRequest)
        {
            var user = await _userManager.FindByEmailAsync(loginRequest.Email);

            if (user == null)
            {
                return Result<LoginResponse>.UnAuthorized(new List<string> { "Invalid email or password." });
            }
            var result = await _signinManager.CheckPasswordSignInAsync(user, loginRequest.Password, true);
            if(result.IsNotAllowed)
            {
                return Result<LoginResponse>.Forbidden(new List<string> { "Email confirmation is required." });
            }
            if (result.IsLockedOut)
            {
                return Result<LoginResponse>.Forbidden(new List<string> { "User account is locked out." });
            }
            if(!result.Succeeded)
            {
                return Result<LoginResponse>.UnAuthorized(new List<string> { "Invalid email or password." });
            }   
            var token = await _tokenService.GenerateTokenAsync(user);

            return Result<LoginResponse>.Success(new LoginResponse { Token = token });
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

    }
}
