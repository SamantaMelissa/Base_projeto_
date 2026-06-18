using estrutura_prova2_saep.DTO.Usuario;
using estrutura_prova2_saep.Exceptions;
using estrutura_prova2_saep.Interfaces;
using estrutura_prova2_saep.Models;

namespace estrutura_prova2_saep.Applications.Services
{
    public class UsuarioService
    {
        private readonly IUsuarioRepository _repository;

        public UsuarioService(IUsuarioRepository repository) => _repository = repository;

        private static LerUsuarioDTO LerDTO(Usuario usuario)
        {
            LerUsuarioDTO lerDTO = new LerUsuarioDTO
            {
                Nome = usuario.Nome,
                NIF = usuario.Nif,
                StatusUsuario = usuario.StatusUsuario,
                TipoUsuario = usuario.TipoUsuario,
                Cargo = usuario.Cargo
            };

            return lerDTO;
        }

        /*
         
                     List<Usuario> usuarios = _repository.Listar();

            List<LerUsuarioDto> usuariosDto = usuarios.Select(usuarioBanco => LerDto(usuarioBanco)).ToList();
            return usuariosDto;
         */


        public List<LerUsuarioDTO> Listar()
        {

            List<Usuario> lerUsuario = _repository.Listar();

            List<LerUsuarioDTO> usuarioDTOS = lerUsuario.Select(usuarioBanco => LerDTO(usuarioBanco)).ToList();

            return usuarioDTOS;

            
        }

        public LerUsuarioDTO BuscarPorId(int usuarioId)
        {
            Usuario usuarioBanco = _repository.BuscarPorId(usuarioId);

            if (usuarioBanco == null)
                throw new DomainException("Usuario não encontrado");

            return LerDTO(usuarioBanco);
        }

        public LerUsuarioDTO BuscarPorNome(string nome)
        {
            Usuario usuarioBanco = _repository.BuscarPorNome(nome);
            if (usuarioBanco == null)
                throw new DomainException("Usuario não encontrado");

            return LerDTO(usuarioBanco);
        }

        public LerUsuarioDTO Adicionar( CriarUsuarioDTO usuarioDTO)
        { 
            Usuario usuario = new Usuario
            {
                Nome = usuarioDTO.Nome,
                Senha = usuarioDTO.Senha,
                Cargo = usuarioDTO.Cargo,
                TipoUsuario = usuarioDTO.TipoUsuario
            };

            return LerDTO(usuario);
        }

        //public LerUsuarioDTO Atualizar(int usuarioId, LerUsuarioDTO lerDTO)
        //{
        //    Usuario usuarioBanco = _repository.BuscarPorId(usuarioId);

        //    if (usuarioBanco == null)
        //        throw new DomainException("Usuário não encontrado");


            
        //    usuarioBanco.Nome = lerDTO.Nome;
        //    usuarioBanco.Nif = lerDTO.NIF;
        //    usuarioBanco.TipoUsuario = lerDTO.TipoUsuario;
        //    usuarioBanco.Cargo = lerDTO.Cargo;


        //    _repository.Atualizar(usuarioBanco);

        //    return LerDTO(usuarioBanco);

        //}


        //public void Remover(int usuarioId)
        //{
        //    Usuario usuario = _repository.BuscarPorId(usuarioId);

        //    if(usuario == null)
        //        throw new DomainException("Usuário não encontrado");

        //    _repository.Remover(usuarioId);
        //}
    }   
}
