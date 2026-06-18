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

        public List<produto> Listar()
        {
            return _context.produto.ToList();
        }

        public List<produto> ListarPorNome(string nome)
        {
            return _context.produto.Where(p => p.nome == nome).ToList();
        }

        public List<produto> ListarPorData(DateOnly data)
        {
            return _context.produto.Where(p => p.data_cadastro == data).ToList();
        }

        public produto ObterPorId(int id)
        {
            return _context.produto.Find(id);
        }

        public bool UsuarioAutorizado(int id)
        {
            usuario usuarioBanco = _context.usuario.Find(id);

            if (usuarioBanco.id_tipoUsuarioNavigation.nomeTipo == "ADMINISTRADOR")
            {
                return true;
            }
            else
            {
                return false;
            }
        }        public void Adicionar(produto produto)
        {
            _context.produto.Add(produto);  
            _context.SaveChanges();
        }

        public void Deletar(int id)
        {
            produto produto = _context.produto.Find(id);
            if (produto == null)
            {
                return;
            }

            _context.produto.Remove(produto);   
        }

        public void Atualizar(produto produto)
        {
            produto produtoBanco = _context.produto.Find(produto.id_produto);
            if (produtoBanco == null)
            {
                return;
            }

            produtoBanco.quantidade_estoque = produto.quantidade_estoque;
            produtoBanco.nome = produto.nome;
            produtoBanco.minimo_estoque = produto.minimo_estoque;
            produtoBanco.maximo_estoque = produto.maximo_estoque;
            produtoBanco.valor_unitario = produto.valor_unitario;

            _context.SaveChanges();
        }
    }
}
