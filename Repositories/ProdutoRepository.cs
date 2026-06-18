using estrutura_prova2_saep.Contexts;
using estrutura_prova2_saep.Domains;
using estrutura_prova2_saep.Interfaces;

namespace estrutura_prova2_saep.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly empresaContext _context;

        public ProdutoRepository(empresaContext context)
        {
            _context = context;
        }

        public List<produto> listarProdutos()
        {
            return _context.produto.ToList();
        }

        public produto listarPorId(int id)
        {
            return _context.produto.Find(id);
        }

        public void atualizarProduto(produto produto)
        {

            produto? produtoBanco = _context.produto.FirstOrDefault(usuarioAux => usuarioAux.id_produto == produto.id_produto);

            if (produtoBanco == null)
            {
                return;
            }

            produtoBanco.movimentacao =   produto.movimentacao;
            produtoBanco.data_cadastro = produto.data_cadastro;
            produtoBanco.valor_unitario = produto.valor_unitario;
            produtoBanco.maximo_estoque = produto.maximo_estoque;
            produtoBanco.minimo_estoque = produto.minimo_estoque;
            produtoBanco.quantidade_estoque = produto.quantidade_estoque;



            _context.SaveChanges();
        }


        public void adicionarProduto(produto produto)
        {
            _context.produto.Add(produto);
            _context.SaveChanges();
        }

        public void deletarProduto(int id)
        {
            _context.Remove(id);
            _context.SaveChanges();
        }

    }
}
