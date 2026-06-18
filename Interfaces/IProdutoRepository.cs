using estrutura_prova2_saep.Domains;

namespace estrutura_prova2_saep.Interfaces
{
    public interface IProdutoRepository
    {
        List<produto> Listar();
        produto? ObterPorId(int id);
        void Adicionar(produto prod);
        void Atualizar(produto prod);
        void Remover(int id);
    }
}
