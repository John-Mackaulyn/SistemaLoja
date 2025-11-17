using ApiAutenticacao.DTOs;
using ApiAutenticacao.Models;

namespace ApiAutenticacao.Services
{
    public interface IAuthenticationService
    {
        Task<User> RegisterAsync(RegisterDTO dto);

        Task<string?> LoginAsync(LoginDTO dto);
    }
}