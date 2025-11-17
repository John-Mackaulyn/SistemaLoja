using Microsoft.AspNetCore.Mvc;
using ApiAutenticacao.Models;
using ApiAutenticacao.Services;
using ApiAutenticacao.Data;
using ApiAutenticacao.DTOs;
using Microsoft.EntityFrameworkCore;

namespace ApiAutenticacao.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly TokenService _tokenService;

        public AuthController(AppDbContext context, TokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO login)
        {
            var usuario = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == login.Email);

            if (usuario == null)
                return Unauthorized("Usuário não encontrado");

            bool senhaCorreta = BCrypt.Net.BCrypt.Verify(login.Password, usuario.PasswordHash);

            if (!senhaCorreta)
                return Unauthorized("Senha incorreta");

            var token = _tokenService.GenerateToken(usuario);

            return Ok(new { token });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDTO novoUsuario)
        {
            var usuarioExistente = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == novoUsuario.Email);

            if (usuarioExistente != null)
                return BadRequest("Email já está sendo usado.");

            var senhaHash = BCrypt.Net.BCrypt.HashPassword(novoUsuario.Password);

            var usuario = new User
            {
                Name = novoUsuario.Name,
                Email = novoUsuario.Email,
                PasswordHash = senhaHash
            };

            _context.Users.Add(usuario);
            await _context.SaveChangesAsync();

            return Ok("Usuário registrado com sucesso!");
        }

    }
}
