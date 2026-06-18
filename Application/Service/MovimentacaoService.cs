using estrutura_prova2_saep.Domains;
using estrutura_prova2_saep.Dtos.MovimentacaoDto;
using estrutura_prova2_saep.Interfaces;

namespace estrutura_prova2_saep.Application.Service
{
    public class MovimentacaoService
    {
        private readonly IMovimetntacaoRepository _repository;

        public MovimentacaoService(IMovimetntacaoRepository repository)
        {
            _repository = repository;
        }

        public List<LerMovimentacaoDto> Listar()
        {
            return _repository.Listar().Select(m => new LerMovimentacaoDto
            {
                datetime_movimentacao = m.datetime_movimentacao,
                id_movimentacao = m.id_movimentacao,
                id_produto = m.id_produto,
                id_usuario = m.id_usuario,
                nomeUsuario = m.id_usuarioNavigation.nome,
                quantidade = m.quantidade,
                tipo = m.tipo,
            }).ToList();
        }
        public List<LerMovimentacaoDto> ListarPorUsuario(int idUsuario)
        {
            return _repository.ListarPorUsuario(idUsuario).Select(m => new LerMovimentacaoDto
            {
                datetime_movimentacao = m.datetime_movimentacao,
                id_movimentacao = m.id_movimentacao,
                id_produto = m.id_produto,
                id_usuario = m.id_usuario,
                nomeUsuario = m.id_usuarioNavigation.nome,
                quantidade = m.quantidade,
                tipo = m.tipo,
            }).ToList();
        }
        public List<LerMovimentacaoDto> ListarPorData(DateTime data)
        {
            return _repository.ListarPorData(data).Select(m => new LerMovimentacaoDto
            {
                datetime_movimentacao = m.datetime_movimentacao,
                id_movimentacao = m.id_movimentacao,
                id_produto = m.id_produto,
                id_usuario = m.id_usuario,
                nomeUsuario = m.id_usuarioNavigation.nome,
                quantidade = m.quantidade,
                tipo = m.tipo,
            }).ToList();
        }

        public void movimentar(CriarMovimentacaoDto dto)
        {
            var produto = _repository.ObterProdutoId(dto.id_produto);

            if(produto == null)
            {
                throw new Exception("Produto não encontrado.");
            }

            if(produto.quantidade_estoque < dto.quantidade)
            {
                throw new Exception($"Saída não permitida: estoque insuficiente. Disponivel:{produto.quantidade_estoque}. Solicitado:{dto.quantidade}");
            }

            if (!_repository.UsuarioExiste(dto.id_usuario))
            {
                throw new Exception("Usuario não encontrado.");
            }

            if (!_repository.ProdutoExiste(dto.id_produto))
            {
                throw new Exception("Produto não encontrado.");
            }

            produto.quantidade_estoque -= dto.quantidade;

            movimentacao movimentacao = new movimentacao
            {
                quantidade = dto.quantidade,
                id_produto = dto.id_produto,
                id_usuario = dto.id_usuario,
                tipo = dto.tipo,
            };

            _repository.Movimentar(movimentacao, produto);
        }
    }
}
