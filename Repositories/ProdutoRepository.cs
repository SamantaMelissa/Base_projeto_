using estrutura_prova2_saep.Contexts;
using estrutura_prova2_saep.Domains;
using estrutura_prova2_saep.Interfaces;
using System.Runtime.CompilerServices;

namespace estrutura_prova2_saep.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly empresaContext _context;

        public ProdutoRepository(empresaContext context)
        {
            _context = context;
        }

        public void Adicionar(produto Produto)
        {
             _context.produto.Add(Produto);
            _context.SaveChanges();
        }

        public void Atualizar(produto Produto)
        {
            produto? p = _context.produto.FirstOrDefault(pr => pr.id_produto == Produto.id_produto);

            if (p != null) return;

            p.nome = Produto.nome;
            p.quantidade_estoque = Produto.quantidade_estoque;
            p.valor_unitario = Produto.valor_unitario;
            p.data_cadastro = Produto.data_cadastro;
            p.minimo_estoque = Produto.minimo_estoque;
            p.maximo_estoque = Produto.maximo_estoque;

            _context.SaveChanges();
        }

        public List<produto> ListarProduto()
        {
            return _context.produto.OrderBy(p => p.nome).ToList();
        }

        public produto ObterPorId(int id)
        {
            return _context.produto.Find(id);
        }

        public void Remover(int id)
        {
            produto? produtoo = _context.produto.FirstOrDefault(pr => pr.id_produto == id);

            if (produtoo != null) return;

            _context.produto.Remove(produtoo);
        }
    }
}
