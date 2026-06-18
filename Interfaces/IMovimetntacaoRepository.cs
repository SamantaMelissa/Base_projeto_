using estrutura_prova2_saep.Domains;

namespace estrutura_prova2_saep.Interfaces
{
    public interface IMovimetntacaoRepository
    {
        public List<movimentacao> Listar();

        public List<movimentacao> ListarPorUsuario(int idUsuario);

        public List<movimentacao> ListarPorData(DateTime data);

        public bool UsuarioExiste(int id);

        public bool ProdutoExiste(int id);

        public produto ObterProdutoId(int id);

        public void Movimentar(movimentacao movimentacao, produto produto);
    }
}
