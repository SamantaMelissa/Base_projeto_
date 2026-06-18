using estrutura_prova2_saep.DTOs.UsuarioDto;
using estrutura_prova2_saep.Exceptions;
using estrutura_prova2_saep.Interfaces;
using estrutura_prova2_saep.Models;
using System.Security.Cryptography;
using System.Text;

namespace estrutura_prova2_saep.Applications.Services
{
    public class UsuarioService
    {
        private readonly IUsuarioRepository _repository;

        public UsuarioService(IUsuarioRepository repository)
        {
            _repository = repository;
        }

        private static LerUsuarioDto LerDto(Usuario usuario)
        {
            LerUsuarioDto LerUsuario = new LerUsuarioDto()
            {
                IdUsuario = usuario.IdUsuario,
                Nome = usuario.Nome,
                Email = usuario.Email,
                IdTipoUsuario = usuario.IdTipoUsuario
            };

            return LerUsuario;
        }

        public static byte[] HashSenha(string senha)
        {
            if (string.IsNullOrWhiteSpace(senha)) 
            {
                throw new DomainException("Insira uma senha.");
            }

            using var sha256 = SHA256.Create();
            return sha256.ComputeHash(Encoding.UTF8.GetBytes(senha));
        }

        public List<LerUsuarioDto> Listar()
        {
            List<Usuario> usuarios = _repository.Listar();

            List<LerUsuarioDto> usuariosDto = usuarios.Select(uB => LerDto(uB)).ToList();

            return usuariosDto;
        }

        public LerUsuarioDto Adicionar(CriarUsuarioDto usuarioDto)
        {
            Usuario usuario = new Usuario 
            {
                Nome = usuarioDto.Nome,
                Email = usuarioDto.Email,
                Senha = HashSenha(usuarioDto.Senha),
                IdTipoUsuario = usuarioDto.IdTipoUsuario
            };

            _repository.Adicionar(usuario); 

            return LerDto(usuario);
        }
    }
}
