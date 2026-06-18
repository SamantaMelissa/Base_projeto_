using estrutura_prova2_saep.Context;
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

        public List<produto> Listar()
        {
            return _context.produto.ToList();
        }

        public produto BuscarPorId(int id)
        {
            return _context.produto.FirstOrDefault(produto => produto.id_produto == id);
        }

        public produto? ObterPorNome(string nome)
        {
            return _context.produto.First(produto => produto.nome == nome);
        }

        public void Adicionar(produto produto)
        {
            _context.produto.Add(produto);
            _context.SaveChanges();
        }

        public void Atualizar(produto produto)
        {
            produto produtoBanco = _context.produto.Find(produto.id_produto);

            if (produtoBanco == null)
            {
                return;
            }

            produtoBanco.nome = produto.nome;
            produtoBanco.quantidade_estoque = produto.quantidade_estoque;
            produtoBanco.valor_unitario = produto.valor_unitario;
            produtoBanco.data_cadastro = produto.data_cadastro;
            produtoBanco.minimo_estoque = produto.minimo_estoque;
            produtoBanco.maximo_estoque = produto.maximo_estoque;

            _context.SaveChanges();
        }
    }
}
