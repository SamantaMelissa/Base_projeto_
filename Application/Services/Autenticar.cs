using estrutura_prova2_saep.Application.Authentication;
using estrutura_prova2_saep.DTO.LoginDto;
using estrutura_prova2_saep.DTO.UsuarioDto;
using estrutura_prova2_saep.Interfaces;
using Microsoft.AspNetCore.Identity.Data;

namespace estrutura_prova2_saep.Application.Services
{
    public class Autenticar
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly GeradorToken _authentication;

        public Autenticar(IUsuarioRepository usuarioRepository, GeradorToken authentication)
        {
            _usuarioRepository = usuarioRepository;
            _authentication = authentication;
        }

        public Token LoginRequest(LoginDto dto)
        {
            var usuario = _usuarioRepository.ListarUsuarios().Find(u => u.email == dto.email);

            if (usuario == null) throw new Exception("Email ou senha Inválidos");

            if (usuario.senha != dto.senha) throw new Exception("Email ou senha Inválidos");

            var token = _authentication.GerarToken(usuario);

            Token novoToken = new Token() { TokenString = token };

            return novoToken;
        }
    }
}
