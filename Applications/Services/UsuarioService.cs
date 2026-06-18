using estrutura_prova2_saep.DTO.UsuarioDto;
using estrutura_prova2_saep.Interfaces;
using estrutura_prova2_saep.Models;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace estrutura_prova2_saep.Applications.Services
{
    public class UsuarioService
    {
        private readonly IUsuarioRepository _repository;

        private static LerUsuarioDto LerDto(Usuario usuario)
        {
            LerUsuarioDto LerUsuario = new LerUsuarioDto
            {
                nome = usuario.nome_usuario,
                tipo_usuario = usuario.tipo_usuario
            };
            return LerUsuario;
        }
        public UsuarioService(IUsuarioRepository repository)
        {
            _repository = repository;
        }

        public List<LerUsuarioDto> Listar()
        {
            List<Usuario> usuarios = _repository.Listar();
            List<LerUsuarioDto> usuariosDto = usuarios.Select(usuarioBanco => LerDto(usuarioBanco)).ToList();
            return usuariosDto;
        }
        public LerUsuarioDto ObterPorId(int id)
        {
            Usuario usuario = _repository.ObterPorId(id);

            if (usuario == null)
            {
                throw new Exception("Usuario nao existe");
            }

            return LerDto(usuario);
        }

        public List<LerUsuarioDto> ListarPorTipo(string nome)
        {
           List<Usuario> usuario = _repository.ListarPorTipo(nome);
           List<LerUsuarioDto> usuarioDto = usuario.Select(usuarioBanco => LerDto(usuarioBanco)).ToList();
           if(usuario == null)
           { 
                throw new Exception("Cargo nao encontrado");
           }
            return usuarioDto;
        }
        public LerUsuarioDto Adicionar(AdicionarUsuarioDto usuarioDto)
        {
            if (string.IsNullOrWhiteSpace(usuarioDto.nome) || string.IsNullOrEmpty(usuarioDto.tipoUsuario))
            {
                throw new Exception("nome ou cargo invalido");
            }
            if (usuarioDto.tipoUsuario != "Administrador" || usuarioDto.tipoUsuario != "Operador de Almoxarifado")
            {
                throw new Exception("cargo invalido");
            }


            Usuario usuario = new Usuario
            {
                nome_usuario = usuarioDto.nome,
                tipo_usuario = usuarioDto.tipoUsuario
            };

            _repository.Adicionar(usuario);
            return LerDto(usuario);
        }

        public LerUsuarioDto Atualizar(AdicionarUsuarioDto usuarioDto, int id)
        {
            Usuario usuario = _repository.ObterPorId(id);

            if (usuario == null)
            {
                throw new Exception("Usuario nao existe");
            }

            if (string.IsNullOrWhiteSpace(usuarioDto.nome))
            {
                throw new Exception("nome invalido");
            }

            
            if (usuarioDto.tipoUsuario != "Administrador" || usuarioDto.tipoUsuario != "Operador de Almoxarifado")
            {
                throw new Exception("cargo invalido");
            }

            usuario.nome_usuario = usuarioDto.nome;
            usuario.tipo_usuario = usuarioDto.tipoUsuario;

            _repository.Atualizar(usuario);

            return LerDto(usuario);
        }
        public void Remover(int id)
        {
            Usuario usuario = _repository.ObterPorId(id);

            if (usuario == null)
            {
                throw new Exception("usuario nao encontrado");
            }

            _repository.Remover(id);
        }
    }
}
