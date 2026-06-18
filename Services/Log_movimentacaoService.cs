using estrutura_prova2_saep.Domains;
using estrutura_prova2_saep.Interfaces;

namespace estrutura_prova2_saep.Services
{
    public class Log_movimentacaoService 
    {
        private readonly ILog_movimentacaoRepository _repository;
        private readonly IProdutoRepository _repositoryP;

        public Log_movimentacaoService(ILog_movimentacaoRepository repository, IProdutoRepository repositoryP)
        {
            _repository = repository;
            _repositoryP = repositoryP;
        }


        public List<log_movimentacao> Listar()
        {
            List<log_movimentacao> logs = _repository.listar();

            return logs;
        }
    }
}
