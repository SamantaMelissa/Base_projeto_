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

        public void Adicionar(produto prod)
        {
            _context.produto.Add(prod); 
            _context.SaveChanges();
        }

        public void Atualizar(produto prod)
        {
            produto? produtoBanco = _context.produto.FirstOrDefault(prodAux => prodAux.id_produto == prod.id_produto);

            if (produtoBanco != null)
                return;

            produtoBanco.nome = prod.nome;
            produtoBanco.quantidade_estoque = prod.quantidade_estoque; 
            produtoBanco.valor_unitario = prod.valor_unitario;  
            produtoBanco.minimo_estoque = prod.minimo_estoque;
            produtoBanco.maximo_estoque = prod.maximo_estoque;

            _context.SaveChanges();
        }

        public List<produto> Listar()
        {
            return _context.produto.ToList();
        }

        public produto? ObterPorId(int id)
        {
            return _context.produto.Find(id);
        }

        public void Remover(int id)
        {
            produto? produtoBanco = _context.produto.FirstOrDefault(produtoAux => produtoAux.id_produto == id);

            if (produtoBanco == null)
            {
                return;
            }

            _context.produto.Remove(produtoBanco);
            _context.SaveChanges();
        }
    }
}
