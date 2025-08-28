using GestorSolicitud.Application.DTOs;
using GestorSolicitud.Application.Handlers;
using GestorSolicitud.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace GestorSolicitud.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly LoginUserHandler _loginUserHandler;
        private readonly RegisterUserHandler _registerUserHandler;
        private readonly IConfiguration _configuration;
        public AuthController(LoginUserHandler loginUserHandler, RegisterUserHandler registerUserHandler, IConfiguration configuration)
        {
            _loginUserHandler = loginUserHandler;
            _registerUserHandler = registerUserHandler;
            _configuration = configuration;
        }
        // POST api<AuthController>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var user = await _loginUserHandler.Handle(loginDto);

            if (user == null)
                return Unauthorized("Credenciales inválidas");

            var token = GenerateJwtToken(user);

            return Ok(new
            {
                token,
                username = user.DescNombreUsuario,
                userId = user.IdUsuario
            });
        }

        // POST api<AuthController>
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            try
            {
                var user = await _registerUserHandler.Handle(registerDto);

                return Ok(new
                {
                    user.IdUsuario,
                    user.DescNombreUsuario
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        //Métodos auxiliares 
        private string GenerateJwtToken(Usuario user)
        {
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.DescNombreUsuario),
                new Claim("userId", user.IdUsuario.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}

