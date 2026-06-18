using estrutura_prova2_saep.Domains;

namespace estrutura_prova2_saep.Interfaces
{
    public interface IProdutoRepository
    {
        List<produto> ListarProduto();
        void CadastrarProduto();
        void DeletarProduto(int id);
        void AtualizarProduto(int id);
    }
}
