using estrutura_prova2_saep.Domains;

namespace estrutura_prova2_saep.Interfaces
{
    public interface IProdutoRepository
    {
        List<produto> ListarProduto();
        produto ObterPorId(int id);
        void Adicionar(produto produto);
        void Atualizar (produto produto);
        void Remover (int id);

    }
}
