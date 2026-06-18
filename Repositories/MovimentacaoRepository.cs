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

        public void Adicionar(movimentacao mov)
        {
            _context.movimentacao.Add(mov);
            _context.SaveChanges();
        }

        public List<movimentacao> Listar()
        {
            return _context.movimentacao.ToList();
        }

        public movimentacao? ObterPorId(int id)
        {
            return _context.movimentacao.Find(id);  
        }

        public void Remover(int id)
        {
            movimentacao? movimentacaoBanco = _context.movimentacao.FirstOrDefault(movAux => movAux.id_movimentacao == id);

            if(movimentacaoBanco == null) 
                return;

            _context.movimentacao.Remove(movimentacaoBanco);
            _context.SaveChanges();
        }
    }
}
