using estrutura_prova2_saep.Exceptions;
using estrutura_prova2_saep.Applications.Conversoes;
using estrutura_prova2_saep.DTOs.UsuarioDto;
using estrutura_prova2_saep.Repositories;

namespace estrutura_prova2_saep.Applications.Services
{
    public class UsuarioService
    {
        private readonly UsuarioRepository _repository;

        public UsuarioService(UsuarioRepository repository)
        {
            _repository = repository;
        }

        public List<LerUsuarioDto> Listar()
        {
            return _repository.Listar().Select(u => UsuarioConversao.ConverterParaDto(u)).ToList();
        }

        public LerUsuarioDto ObterPorId(Guid id)
        {
            var usuario = _repository.ObterPorId(id);
            if (usuario == null)
            {
                throw new DomainException("Usuario não encontrado");
            }
            return UsuarioConversao.ConverterParaDto(usuario);
        }

        public void Cadastrar(CriarUsuarioDto criarDto)
        {
            _repository.Cadastrar(UsuarioConversao.DtoParaDomains(criarDto));
        }
        public void Atualizar(Guid id, CriarUsuarioDto atualizarDto)
        {
            var usuario = _repository.ObterPorId(id);
            if (usuario == null)
            {
                throw new DomainException("Usuario não encontrado.");
            }

            usuario.Nome = atualizarDto.Nome;
            usuario.Email = atualizarDto.Email;
            usuario.TipoUsuarioID = atualizarDto.TipoUsuarioID;

            _repository.Atualizar(id, usuario);
        }

        public void Deletar(Guid id)
        {
            _repository.Deletar(id);
        }
    }
}
