using estrutura_prova2_saep.Context;

namespace estrutura_prova2_saep.Interfaces
{
    public interface IMovimentacaoRepository
    {
        List<movimentacao> Listar();

        IMovimentacaoRepository BuscarPorId(int id);
    }
}
