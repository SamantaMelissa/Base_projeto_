using Context;
using estrutura_prova2_saep.Interfaces;
using estrutura_prova2_saep.Models;

namespace estrutura_prova2_saep.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {

        private readonly AppDbContext _context;
        public ProdutoRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Produto> Listar()
        {
            return _context.Produto.ToList();
        }

        public Produto BuscarPorNome(string nome)
        {
            return _context.Produto.Find(nome);

        }

        public Produto BuscarPorData(DateTime data)
        {
            return _context.Produto.Find(data);
        }

        public void Adicionar(Produto produto)
        {
            _context.Produto.Add(produto);
            _context.SaveChanges();
        }
    }
}
