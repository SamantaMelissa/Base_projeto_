using estrutura_prova2_saep.Domains;
using estrutura_prova2_saep.DTOs.MovimentacaoDto;
using estrutura_prova2_saep.DTOs.UsuarioDto;
using estrutura_prova2_saep.Repositories;

namespace estrutura_prova2_saep.Applications.Services
{
    public class MovimentacaoService
    {
        private readonly MovimentacaoRepository _repository;

        public MovimentacaoService(MovimentacaoRepository repository)
        {
            _repository = repository;
        }

        private static ListarMovimentacaoDto LerDto(movimentacao mov)
        {
            ListarMovimentacaoDto lerMovimentacao = new ListarMovimentacaoDto
            {
                id_movimentacao = mov.id_movimentacao,
                tipo = mov.tipo,
                quantidade = mov.quantidade,
                id_usuario = mov.id_usuario,
                id_produto = mov.id_produto,
                data_movimentacao = mov.datetime_movimentacao
            };

            return lerMovimentacao;
        }

        public List<ListarUsuarioDto> Listar()
        {

        }
    }
}
