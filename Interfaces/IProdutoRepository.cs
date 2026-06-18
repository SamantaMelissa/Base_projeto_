using estrutura_prova2_saep.Models;

namespace estrutura_prova2_saep.Interfaces
{
    public interface IProdutoRepository
    {
        public List<Produto> Listar();
        public Produto BuscarPorNome(string nome);
        public Produto BuscarPorData(DateTime data);
        public void Adicionar(Produto produto);
    }
}
