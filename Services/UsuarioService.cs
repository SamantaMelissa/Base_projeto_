using estrutura_prova2_saep.Context;
using estrutura_prova2_saep.DTOs.UsuarioDTO;
using estrutura_prova2_saep.Exceptions;
using estrutura_prova2_saep.Interfaces;

namespace estrutura_prova2_saep.Services
{
    public class UsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;

        public UsuarioService(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        private static ListarUsuarioDto ListarDto(usuario usuario)
        {
            ListarUsuarioDto lerUsuario = new ListarUsuarioDto
            {
                id_usuario = usuario.id_usuario,
                Nome = usuario.nome,
                Tipo = usuario.tipo,
            };

            return lerUsuario;
        }

        public static ListarUsuarioDto ConverterParaDto(usuario usuario)
        {
            return new ListarUsuarioDto
            {
                id_usuario = usuario.id_usuario,
                Nome = usuario.nome,
                Tipo = usuario.tipo
            };
        }

        public List<ListarUsuarioDto> Listar()
        {
            List<usuario> usuarios = _usuarioRepository.Listar();

            return usuarios.Select(usuario => ConverterParaDto(usuario)).ToList();
        }

        public ListarUsuarioDto BuscarPorId(int usuarioId)
        {
            usuario usuario = (usuario)_usuarioRepository.BuscarPorId(usuarioId);

            if (usuario == null)
            {
                throw new DomainException("Usuário não encontrado.");
            }

            return ConverterParaDto(usuario);
        }

        public ListarUsuarioDto ObterPorNome(string nome)
        {
            usuario? usuario = _usuarioRepository.ObterPorNome(nome);

            if (usuario == null)
            {
                throw new Exception("Usuário não existe.");
            }

            return ListarDto(usuario);
        }

        public void Adicionar(CriarUsuarioDto dto)
        {
            usuario usuarioDto = new usuario
            {
                nome = dto.Nome,
                tipo = dto.Tipo,
            };

            _usuarioRepository.Adicionar(usuarioDto);
        }

        public void Atualizar(int id, CriarUsuarioDto dto)
        {
            usuario usuarioBanco = (usuario)_usuarioRepository.BuscarPorId(id);

            if (usuarioBanco == null)
            {
                throw new DomainException("Usuário não encontrado.");
            }

            usuarioBanco.nome = dto.Nome;
            usuarioBanco.tipo = dto.Tipo;

            _usuarioRepository.Atualizar(usuarioBanco);
        }
    }
}
