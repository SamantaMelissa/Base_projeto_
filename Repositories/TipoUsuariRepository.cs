using estrutura_prova2_saep.Contexts;
using estrutura_prova2_saep.Domains;
using estrutura_prova2_saep.Interfaces;

namespace estrutura_prova2_saep.Repositories
{
    public class TipoUsuariRepository : ItipoUsuarioRepository
    {
        private readonly empresaContext _context;

        public TipoUsuariRepository(empresaContext context) { 
            _context = context;
        }

        public List<tipoUsuario> listar()
        {
            return _context.tipoUsuario.ToList();
        }


        public void adicionar(tipoUsuario tipoUsuario)
        {
            _context.tipoUsuario.Add(tipoUsuario);
            _context.SaveChanges();
        }
    }
}
