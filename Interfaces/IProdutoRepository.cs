using estrutura_prova2_saep.Domains;

namespace estrutura_prova2_saep.Interfaces
{
    public interface IProdutoRepository
    {
        List<produto> Listar();
        produto ObterPorId(Guid id);
        void Cadastrar(produto p);
        void Atualizar(Guid id, produto p);
        void Deletar(Guid id);
    }
}