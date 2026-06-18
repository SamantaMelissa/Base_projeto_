using estrutura_prova2_saep.Domains;
using estrutura_prova2_saep.Dtos.UsuarioDto;
using estrutura_prova2_saep.Interfaces;

namespace estrutura_prova2_saep.Application.Service
{
    public class UsuarioService
    {
        private readonly IUsuarioRepository _repository;

        public UsuarioService(IUsuarioRepository repository)
        {
            _repository = repository;
        }

        public void Adicionar (CriarUsuarioDto dto)
        {
            if (!_repository.TipoUsuarioExiste(dto.id_tipoUsuario)){
                throw new Exception("Tipo do usuario não existe");
            }

            usuario usuario = new usuario
            {
                id_usuario = dto.id_usuario,
                id_tipoUsuario = dto.id_tipoUsuario,
            };
                
            _repository.Adicionar(usuario); 
        }
    }
}
