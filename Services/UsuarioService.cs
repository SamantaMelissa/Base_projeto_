using estrutura_prova2_saep.DTOs.usuarioDto;
using estrutura_prova2_saep.Exceptions;
using estrutura_prova2_saep.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace estrutura_prova2_saep.Services
{
    public class UsuarioService
    {
        private readonly IUsuarioRepository _repository;

        public UsuarioService(IUsuarioRepository repository)
        {
            _repository = repository; 
        }

        public List<LerUsuarioDto> Listar()
        {
            List<Usuario> usuarios = _repository.Listar();  

            List<LerUsuarioDto> usuarioDto = usuarios.Select(usuario => new LerUsuarioDto{
                usuarioID = usuario.UsuarioId,
                Nome = usuario.Nome,
                cpf = usuario.Cpf,
                email = usuario.Email,
                tipoUsuarioID = usuario.TipoUsuarioId,
                nomeTipo = usuario.TipoUsuario.NomeTipo
            }).ToList();

            return usuarioDto;
        }

        private static byte[] HashSenha(string senha)
        {
            if (string.IsNullOrWhiteSpace(senha))
            {
                throw new DomainException("Senha é obrigatória.");
            }

            using var sha256 = SHA256.Create();
            return sha256.ComputeHash(Encoding.UTF8.GetBytes(senha));
        }

        public void Adicionar(CriarUsuarioDto dto)
        {
            if(!_repository.TipoUsuarioExiste(dto.tipoUsuarioID))
            {
                throw new DomainException("Tipo de usuário informado não existe.");
            }

            Usuario usuario = new Usuario
            {
                Nome = dto.Nome,
                Cpf = dto.cpf,
                Email = dto.email,
                Senha = HashSenha(dto.senha),
                TipoUsuarioId = dto.tipoUsuarioID
            };

            _repository.Adicionar(usuario);
        }
    }
}
