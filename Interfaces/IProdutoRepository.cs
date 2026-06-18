using estrutura_prova2_saep.Context;

namespace estrutura_prova2_saep.Interfaces
{
    public interface IProdutoRepository
    {
        List<produto> Listar();

        produto BuscarPorId(int id);

        produto? ObterPorNome(string nome);

        void Adicionar(produto produto);

        void Atualizar(produto produto);
    }
}
