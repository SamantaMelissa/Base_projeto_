using estrutura_prova2_saep.Domains;
using estrutura_prova2_saep.DTO.UsuarioDto;
using estrutura_prova2_saep.Interfaces;
using estrutura_prova2_saep.Repositories;
using Microsoft.EntityFrameworkCore;

namespace estrutura_prova2_saep.Application.Services
{
    public class UsuarioService
    {
        private readonly IUsuarioRepository _repository;

        public UsuarioService(IUsuarioRepository repository)
        {
            _repository = repository;
        }

        private static VerUsuarioDto VerDto(usuario u)
        {
            VerUsuarioDto lerUsuario = new VerUsuarioDto
            {
                email = u.email,
                tipo_usuario = u.tipo_usuario,
                nome = u.nome,
                id_usuario = u.id_usuario,

            };

            return lerUsuario;
        }
        private static CriarUsuarioDto VerCriarDto(usuario u)
        {
            CriarUsuarioDto lerUsuario = new CriarUsuarioDto
            {
                email = u.email,
                tipo_usuario = u.tipo_usuario,
                nome = u.nome,
                //id_usuario = u.id_usuario,
                senha = u.senha
            };

            return lerUsuario;
        }


        public List<VerUsuarioDto> Listar()
        {
            List<usuario> usuarios = _repository.ListarUsuarios();
            List<VerUsuarioDto> usuariosDto = usuarios.Select(u => VerDto(u)).ToList();

            return usuariosDto;
        }

        public VerUsuarioDto Cadastrar(CriarUsuarioDto user)
        {
            usuario novoYsuario = new usuario
            {
                email = user.email,
                nome = user.nome,
                senha = user.nome,
                tipo_usuario = user.tipo_usuario,
            };

            if (novoYsuario.tipo_usuario != "administrador" && novoYsuario.tipo_usuario != "operador") throw new Exception("O usuário só pode ser 'operador' ou 'administrador'");

            _repository.CadastrarUsuario(novoYsuario);

            return VerDto(novoYsuario);
        }

        public void Deletar(int id)
        {
            usuario usuario = _repository.ListarUsuarios().Find(u => u.id_usuario == id);

            _repository.DeletarUsuario(id);
        }

        public void Atualizar(usuario usuario)
        {
            usuario usuarioBanco = _repository.ListarUsuarios().Find(u => u.id_usuario == usuario.id_usuario);

            if (usuarioBanco == null)
            {
                return;
            }

            usuarioBanco.email = usuario.email;
            usuarioBanco.nome = usuario.nome;
            usuarioBanco.senha = usuario.senha;
            usuarioBanco.tipo_usuario = usuario.tipo_usuario;

            //_repository.AtualizarUsuario();
        }
    }
}
