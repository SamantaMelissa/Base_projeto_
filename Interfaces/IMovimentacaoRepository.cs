using estrutura_prova2_saep.Domains;

namespace estrutura_prova2_saep.Interfaces
{
    public interface IMovimentacaoRepository
    {
        List<movimentacao> listarMovimentacao();
        movimentacao listarPorId(int id);
        void delete(int id);
        void adicionar(movimentacao movimentacao);
        void atualizar(movimentacao movimentacao);
    }
}
