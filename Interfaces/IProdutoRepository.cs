using estrutura_prova2_saep.Models.Domains;

namespace estrutura_prova2_saep.Interfaces
{
    public interface IProdutoRepository
    {
        produto ObterPorId(int id);
        void Adicionar(produto p);
        void Atualizar(produto p);
        void Deletar(int id);
    }
}
