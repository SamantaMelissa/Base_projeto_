using estrutura_prova2_saep.Contexts;
using estrutura_prova2_saep.Domains;
using estrutura_prova2_saep.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace estrutura_prova2_saep.Repositories
{
    public class Log_MovimentacaoRepository:ILog_movimentacaoRepository
    {
        private readonly empresaContext _context;

        public Log_MovimentacaoRepository(empresaContext context) {
            context = _context;
        }

        public List<log_movimentacao> listar()
        {
            return _context.log_movimentacao.ToList();
        }

        

    }
}
