using estrutura_prova2_saep.Contexts;
using estrutura_prova2_saep.Domains;
using estrutura_prova2_saep.Interfaces;

namespace estrutura_prova2_saep.Repositories
{
    public class MovimentacaoRepository : IMovimentacaoRepository
    {
        private readonly empresaContext _context;

        public MovimentacaoRepository(empresaContext context)
        {
            _context = context;
        }


        public List<movimentacao> listarMovimentacao()
        {
            return _context.movimentacao.ToList();
        }

        public movimentacao listarPorId(int id)
        {
            return _context.movimentacao.Find(id);
        }

        public void atualizar(movimentacao movimentacao)
        {

            movimentacao? movimentacaoBanco = _context.movimentacao.FirstOrDefault(usuarioAux => usuarioAux.id_movimentacao == movimentacao.id_movimentacao);

            if (movimentacaoBanco == null)
            {
                return;
            }

            movimentacaoBanco.tipo = movimentacao.tipo;
            movimentacaoBanco.quantidade = movimentacao.quantidade;
            movimentacaoBanco.datetime_movimentacao = movimentacao.datetime_movimentacao;

            _context.SaveChanges();
        }


        public void adicionar(movimentacao movimentacao)
        {
            _context.movimentacao.Add(movimentacao);
            _context.movimentacao.Add(movimentacao);
            _context.SaveChanges();
        }

        public void delete(int id)
        {
            _context.Remove(id);
            _context.SaveChanges();
        }

    }
}
