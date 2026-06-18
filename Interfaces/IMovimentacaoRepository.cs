using estrutura_prova2_saep.Domains;

namespace estrutura_prova2_saep.Interfaces
{
    public interface IMovimentacaoRepository
    {
        List<movimentacao> Listar();
        movimentacao? ObterPorId(int id);
        void Adicionar(movimentacao mov);
        void Remover(int id);
    }
}
