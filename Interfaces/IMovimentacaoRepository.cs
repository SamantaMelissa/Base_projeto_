using estrutura_prova2_saep.Models;

namespace estrutura_prova2_saep.Interfaces
{
    public interface IMovimentacaoRepository
    {

        public List<Movimentacao> Listar();

        public Movimentacao BuscarPorIdProduto(int produtoId);

        
    }
}
