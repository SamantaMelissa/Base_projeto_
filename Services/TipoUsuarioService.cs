using estrutura_prova2_saep.Domains;
using estrutura_prova2_saep.Exceptions;
using estrutura_prova2_saep.Interfaces;
using estrutura_prova2_saep.DTOs.TipoUsuarioDto;

namespace estrutura_prova2_saep.Applications.Services
{
    public class TipoUsuarioService
    {
        private readonly ITipoUsuarioRepository _repository;

        public TipoUsuarioService(ITipoUsuarioRepository repository)
        {
            _repository = repository;
        }

        public List<LerTipoUsuarioDto> Listar()
        {
            List<tipo_usuario> tiposUsuario = _repository.Listar();

            List<LerTipoUsuarioDto> tiposUsuarioDto = tiposUsuario.Select(tipoUsuario => new LerTipoUsuarioDto
            {
                TipoUsuarioID = tipoUsuario.id_tipo_usuario,
                NomeTipo = tipoUsuario.nome_tipo_usuario
            }).ToList();

            return tiposUsuarioDto;
        }

        public void Adicionar(CriarTipoUsuarioDto dto)
        {

            tipo_usuario tipoUsuario = new tipo_usuario
            {
                nome_tipo_usuario = dto.NomeTipo
            };

            _repository.Adicionar(tipoUsuario);
        }

    }
}
