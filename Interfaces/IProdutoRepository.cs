using estrutura_prova2_saep.Domains;

namespace estrutura_prova2_saep.Interfaces
{
    public interface IProdutoRepository
    {
        List<produto> listarProdutos();
        produto listarPorId(int id);
        void adicionarProduto (produto produto);
        void atualizarProduto (produto produto);
        void deletarProduto(int produtoId);
    }
}
