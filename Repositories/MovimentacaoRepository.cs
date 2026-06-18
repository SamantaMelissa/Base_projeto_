using estrutura_prova2_saep.Contexts;
using estrutura_prova2_saep.Domains;
using estrutura_prova2_saep.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace estrutura_prova2_saep.Repositories
{
    public class MovimentacaoRepository : IMovimetntacaoRepository
    {
        private readonly empresaContext _context;
        public MovimentacaoRepository(empresaContext context)
        {
            _context = context;
        }
        public List<movimentacao> Listar()
        {
            return _context.movimentacao
                .Include(m => m.id_usuarioNavigation)
                .ToList();
        }

        public List<movimentacao> ListarPorUsuario(int idUsuario)
        {

            return _context.movimentacao
                .Include(m => m.id_usuarioNavigation)
                .Where(m => m.id_usuario == idUsuario)
                .ToList();

        }

        public List<movimentacao> ListarPorData(DateTime data)
        {
            return _context.movimentacao
                .Include(m => m.id_usuarioNavigation)
                .Where(m => m.datetime_movimentacao == data)
                .ToList();
        }

        public produto ObterProdutoId(int id)
        {
            return _context.produto.Find(id);
        }

        public bool ProdutoExiste(int id)
        {
            return _context.produto.Any(p => p.id_produto == id);
        }

        public bool UsuarioExiste(int id)
        {
            return _context.usuario.Any(p => p.id_usuario == id);
        }

        public void Movimentar(movimentacao movimentacao, produto produto)
        {
            produto produtoBanco = _context.produto.Find(produto.id_produto);

            produtoBanco.quantidade_estoque -= movimentacao.quantidade;

            _context.movimentacao.Add(movimentacao);
            _context.SaveChanges(); 
        }
    }
}
